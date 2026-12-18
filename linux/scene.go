package main

import (
	"fmt"
	"math"
	"strings"
)

var themes = []string{"lagoon", "violet", "ember", "mint", "mono"}
var palettes = [][9]int{
	{0x060b1b, 0x101e40, 0x17376a, 0x155297, 0x1078ad, 0x0fa6c3, 0x40dcd7, 0x98fff0, 0xe8fff9},
	{0x0d081f, 0x241546, 0x432779, 0x693fa9, 0x9456d1, 0xc773e5, 0xf19cd8, 0xffcdde, 0xfff5f0},
	{0x140915, 0x351329, 0x652039, 0x9c3041, 0xd44a3a, 0xf47839, 0xffa954, 0xffdb8b, 0xfff6dc},
	{0x03110e, 0x09271f, 0x104733, 0x146443, 0x21945a, 0x44bc72, 0x87e691, 0xc7ffaf, 0xf2ffdf},
	{0x090b10, 0x1c2028, 0x333842, 0x50555f, 0x717884, 0x969ca6, 0xbbc1cb, 0xdce0e6, 0xffffff},
}

type cell struct {
	ch  byte
	ink int
}
type scene struct {
	theme           int
	sky, paused     bool
	speed, swell, t float64
}

func initial() scene        { return scene{sky: true, speed: 1, swell: 1} }
func sin(x float64) float64 { return math.Sin(2 * math.Pi * x) }
func noise(x, y int) float64 {
	a := uint32(x)*2654435761 + uint32(y)*2246822519
	a ^= a >> 16
	a *= 0x7feb352d
	a ^= a >> 15
	return float64(a) / 4294967296
}

func (s scene) draw(w, h int) []cell {
	pixels := make([]cell, w*h)
	scale := min(float64(h), max(10, float64(w)*.48))
	radius := scale * .091
	t := s.t
	for x := 0; x < w; x++ {
		u := float64(x) / (scale * 2)
		dx := (float64(x) - float64(w)*.734) * .5
		// Work from foreground to horizon, skipping hidden water.
		limit := h
		for k := 4; k >= 0 && limit > 0; k-- {
			f := float64(k)
			p := u*(1.94-.235*f) - t*(.092+.015*f) + f*.376
			q := u*.63 + t*.047 + f*.28
			a := p + .115*sin(p-.18) + .105*sin(q)
			ridge := .76*sin(a) + .21*sin(2*p+.12) + .19*sin(q) + .054*sin(4*p+t*.09)
			amp := scale * (.056 + .017*f) * s.swell
			baseline := .41 + .126*f
			if !s.sky {
				amp *= 1.24
				baseline = .17 + .18*f
			}
			top := float64(h)*baseline - amp*ridge
			crest := int(math.Floor(top))
			for y := max(0, crest); y < limit; y++ {
				d := (float64(y) + .5 - top) * 32 / scale
				ripple := sin(3.1*p + d*.71 + t*.29 + .27*sin(q+d*.21))
				glint := 0.0
				if s.sky {
					glint = max(0, 1-math.Abs(dx+scale*.044*ripple)/(scale*(.048+.017*f)))
				}
				i := y*w + x
				if y == crest {
					frac := top - float64(crest)
					ch := byte('~')
					if frac > .68 {
						ch = '_'
					} else if frac < .32 {
						ch = 39
					}
					pixels[i] = cell{ch, min(8, 4+k+int(max(0, ridge*2)+glint))}
				} else {
					fleck := noise(x-int(t*4), y+k*100)
					level := max(0, min(8, int(6.65-d*1.14+ridge*1.1+.77*ripple+glint*2.7+fleck*.55)))
					ch := "  .:~=+*#"[level]
					if level < 2 && ripple > .64 {
						ch = '.'
						if ripple > .92 {
							ch = '-'
						}
					}
					pixels[i] = cell{ch, min(8, 1+k/2+level/2)}
				}
			}
			limit = min(limit, crest)
		}
		if !s.sky {
			continue
		}
		for y := 0; y < limit; y++ {
			dy := float64(y) - float64(h)*.165
			r := math.Hypot(dx, dy)
			seed := noise(x, y)
			if r < radius && math.Hypot(dx-radius*.51, dy+radius*.32) > radius*math.Sqrt(.82) {
				ch := byte('o')
				if r < radius*.84 {
					ch = '@'
				}
				pixels[y*w+x] = cell{ch, 8}
			} else if r > radius*1.35 && seed > .98 {
				shine := sin(t*.19 + seed*400)
				ch := byte('.')
				if seed > .998 && shine > .2 {
					ch = '+'
				}
				pixels[y*w+x] = cell{ch, int(4 + shine*2)}
			}
		}
	}
	return pixels
}

func (s scene) frame(w, h int, ansi bool) string {
	var out strings.Builder
	var colors [9]string
	if ansi {
		for i, c := range palettes[s.theme] {
			channel := 38
			if i == 0 {
				channel = 48
			}
			colors[i] = fmt.Sprintf("\033[%d;2;%d;%d;%dm", channel, c>>16, c>>8&255, c&255)
		}
		out.WriteString(colors[0])
	}
	active := -1
	for i, p := range s.draw(w, h) {
		if ansi && i%w == 0 {
			fmt.Fprintf(&out, "\033[%d;1H", i/w+1)
		}
		if p.ch == 0 {
			p.ch = ' '
		}
		if ansi && p.ch != ' ' && active != p.ink {
			out.WriteString(colors[p.ink])
			active = p.ink
		}
		out.WriteByte(p.ch)
		if !ansi && (i+1)%w == 0 {
			out.WriteByte('\n')
		}
	}
	return out.String()
}
