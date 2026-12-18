package main

import (
	"os"
	"strings"
	"testing"
)

func TestFrame(t *testing.T) {
	s := initial()
	for _, sky := range []bool{true, false} {
		s.sky = sky
		for i := range themes {
			s.theme = i
			for _, size := range [][2]int{{1, 1}, {5, 40}, {80, 24}, {180, 60}} {
				w, h := size[0], size[1]
				for _, height := range []float64{.2, 1, 1.7} {
					s.swell = height
					s.t += .42
					f := s.frame(w, h, false)
					if len(f) != (w+1)*h || strings.Count(f, "\n") != h || strings.ContainsAny(f, "\x00\x1b") {
						t.Fatal("invalid ASCII frame")
					}
					if !strings.Contains(s.frame(w, h, true), "\033[48;2;") {
						t.Fatal("missing palette")
					}
				}
			}
		}
	}
}
func TestTide(t *testing.T) {
	path := os.Getenv("TIDE_STILL")
	if path == "" {
		t.Skip("no reference provided")
	}
	data, err := os.ReadFile(path)
	if err != nil {
		t.Fatal(err)
	}
	if initial().frame(96, 28, false) != strings.ReplaceAll(string(data), "\r", "") {
		t.Fatal("frame differs from Tide")
	}
}
