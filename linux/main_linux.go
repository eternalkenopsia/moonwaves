package main

import (
	"fmt"
	"os"
	"os/signal"
	"slices"
	"syscall"
	"time"
	"unsafe"
)

const usage = "moonwaves [lagoon|violet|ember|mint|mono] [--plain] [--still]\nC colors   S sky   +/- speed   Up/Down height   Space pause   Q quit"

func ioctl(fd, code uintptr, ptr unsafe.Pointer) error {
	_, _, errno := syscall.Syscall(syscall.SYS_IOCTL, fd, code, uintptr(ptr))
	if errno != 0 {
		return errno
	}
	return nil
}

func run(s scene) error {
	var size [4]uint16
	resize := func() error { return ioctl(1, syscall.TIOCGWINSZ, unsafe.Pointer(&size)) }
	if err := resize(); err != nil {
		if err == syscall.ENOTTY {
			fmt.Print(s.frame(96, 28, false))
			return nil
		}
		return err
	}
	var orig syscall.Termios
	if err := ioctl(0, syscall.TCGETS, unsafe.Pointer(&orig)); err != nil {
		return fmt.Errorf("interactive input required: %w", err)
	}
	signals := make(chan os.Signal, 4)
	signal.Notify(signals, syscall.SIGINT, syscall.SIGTERM, syscall.SIGHUP, syscall.SIGWINCH, syscall.SIGQUIT, syscall.SIGTSTP)
	defer signal.Stop(signals)
	raw := orig
	raw.Lflag &^= syscall.ICANON | syscall.ECHO
	raw.Iflag &^= syscall.IXON
	raw.Cc[syscall.VMIN] = 1
	raw.Cc[syscall.VTIME] = 0
	if err := ioctl(0, syscall.TCSETS, unsafe.Pointer(&raw)); err != nil {
		return err
	}
	defer ioctl(0, syscall.TCSETS, unsafe.Pointer(&orig))
	fmt.Print("\033[?1049h\033[?25l")
	defer fmt.Print("\033[0m\033[?25h\033[?1049l")
	keys := make(chan byte, 32)
	go func() {
		defer close(keys)
		var b [1]byte
		for {
			if _, err := os.Stdin.Read(b[:]); err != nil {
				return
			}
			keys <- b[0]
		}
	}()
	tick := time.NewTicker(time.Second / 30)
	defer tick.Stop()
	last := time.Now()
	dirty := true
	esc := 0
	var timeout <-chan time.Time
	for {
		if dirty && size[0] > 0 && size[1] > 1 {
			if int(size[0])*int(size[1]) > 4000000 {
				return fmt.Errorf("terminal size too large")
			}
			if _, err := fmt.Print(s.frame(int(size[1])-1, int(size[0]), true)); err != nil {
				return err
			}
			dirty = false
		}
		select {
		case sig := <-signals:
			if sig != syscall.SIGWINCH {
				return nil
			}
			if err := resize(); err != nil {
				return err
			}
			dirty = true
		case now := <-tick.C:
			if !s.paused {
				s.t += now.Sub(last).Seconds() * s.speed
				dirty = true
			}
			last = now
		case <-timeout:
			return nil
		case ch, ok := <-keys:
			if !ok {
				return nil
			}
			if esc == 1 && (ch == '[' || ch == 'O') {
				esc = 2
				continue
			}
			if esc == 2 {
				if ch == 'A' {
					s.swell = min(1.7, s.swell+.1)
				}
				if ch == 'B' {
					s.swell = max(.2, s.swell-.1)
				}
			} else {
				switch ch {
				case 27:
					esc = 1
					timeout = time.After(100 * time.Millisecond)
					continue
				case 'q', 'Q':
					return nil
				case 's', 'S':
					s.sky = !s.sky
				case 'c', 'C':
					s.theme = (s.theme + 1) % len(themes)
				case ' ':
					s.paused = !s.paused
				case '+', '=':
					s.speed = min(4, s.speed*1.25)
				case '-':
					s.speed = max(.125, s.speed/1.25)
				}
			}
			esc = 0
			timeout = nil
			dirty = true
		}
	}
}

func main() {
	s := initial()
	still := false
	for _, arg := range os.Args[1:] {
		switch arg {
		case "--help", "-h":
			fmt.Println(usage)
			return
		case "--version":
			fmt.Println("moonwaves 1.1.0")
			return
		case "--plain":
			s.sky = false
		case "--still":
			still = true
		default:
			s.theme = slices.Index(themes, arg)
			if s.theme < 0 {
				fmt.Fprintln(os.Stderr, usage)
				os.Exit(2)
			}
		}
	}
	if still {
		fmt.Print(s.frame(96, 28, false))
		return
	}
	if err := run(s); err != nil {
		fmt.Fprintln(os.Stderr, "moonwaves:", err)
		os.Exit(1)
	}
}
