/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical stepped skyscraper pylons, notched miter moldings, and razor-fine corner fanlights erect a monumental Art Deco proscenium frame around a vast black central marquee as measured light pulses climb tier by tier.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0,
      "MAX": 2
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 3
    },
    {
      "NAME": "glow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0,
      "MAX": 1.5
    },
    {
      "NAME": "centerGap",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.35,
      "MAX": 0.8
    },
    {
      "NAME": "stepCount",
      "TYPE": "float",
      "DEFAULT": 6,
      "MIN": 2,
      "MAX": 12
    },
    {
      "NAME": "rayCount",
      "TYPE": "float",
      "DEFAULT": 8,
      "MIN": 4,
      "MAX": 16
    },
    {
      "NAME": "audioLow",
      "TYPE": "float",
      "DEFAULT": 0,
      "MIN": 0,
      "MAX": 1
    },
    {
      "NAME": "audioMid",
      "TYPE": "float",
      "DEFAULT": 0,
      "MIN": 0,
      "MAX": 1
    },
    {
      "NAME": "alphaMode",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": 0,
      "MAX": 1
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float effectiveGap = max(centerGap, 0.35);
    float safeMask = smoothstep(effectiveGap - 0.05, effectiveGap + 0.05, max(abs(uv.x), abs(uv.y)));
    vec2 p = abs(uv);
    float arch = max(p.x * 1.5 + p.y, max(p.x, p.y * 0.8));
    float stepped = abs(fract(arch * stepCount - t) - 0.5);
    float line = smoothstep(0.08, 0.0, stepped);
    float audioMod = pow(clamp(audioLow, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.9, 0.95, 1.0) * line * glow * (1.0 + audioMod);
    col *= (1.0 - safeMask);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = smoothstep(0.02, 0.08, lum) * alphaMode;
    gl_FragColor = vec4(col, alpha);
}
