/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisp stacks of mitered geometric V-shaped laser brackets march symmetrically inward and outward along flanking corridors, projecting sharp luminous trails while preserving an untouched pitch-black central strip.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0,
      "MAX": 3
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 4
    },
    {
      "NAME": "glow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0,
      "MAX": 1.5
    },
    {
      "NAME": "slope",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 2.5
    },
    {
      "NAME": "spacing",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.1,
      "MAX": 1
    },
    {
      "NAME": "centerGap",
      "TYPE": "float",
      "DEFAULT": 0.42,
      "MIN": 0.35,
      "MAX": 0.8
    },
    {
      "NAME": "direction",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": -1,
      "MAX": 1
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
    float t = mod(TIME * speed * direction, 8.0) / 8.0 * 6.2831853;
    float effectiveGap = max(centerGap, 0.35);
    float safeMask = smoothstep(effectiveGap - 0.05, effectiveGap + 0.05, abs(uv.x));
    vec2 folded = vec2(abs(uv.x), abs(uv.y));
    float d = folded.y - slope * folded.x - t * 0.5;
    float p = mod(d, spacing) - spacing * 0.5;
    float audioMod = pow(clamp(audioLow, 0.0, 1.0), 2.5);
    float line = smoothstep(0.04, 0.0, abs(p)) * (1.0 + audioMod * 2.0);
    vec3 col = vec3(0.1, 0.7, 1.0) * line * glow;
    col += vec3(0.8, 0.9, 1.0) * smoothstep(0.015, 0.0, abs(p));
    col *= safeMask;
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = smoothstep(0.02, 0.08, lum) * safeMask * alphaMode;
    gl_FragColor = vec4(col, alpha);
}
