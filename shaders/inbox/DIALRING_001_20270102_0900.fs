/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Precision-etched concentric chronograph rings packed with micro-segmented vernier ticks, caliper notches, and telemetry progress arcs counter-rotate in crisp escapement-timed steps around a stark pitch-black circular safe aperture.",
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
      "DEFAULT": 1,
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
      "DEFAULT": 0.42,
      "MIN": 0.35,
      "MAX": 0.8
    },
    {
      "NAME": "ringCount",
      "TYPE": "float",
      "DEFAULT": 5,
      "MIN": 2,
      "MAX": 10
    },
    {
      "NAME": "tickDensity",
      "TYPE": "float",
      "DEFAULT": 36,
      "MIN": 12,
      "MAX": 72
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
    float r = length(uv);
    float th = atan(uv.y, uv.x);
    float effectiveGap = max(centerGap, 0.35);
    float safeMask = smoothstep(effectiveGap - 0.05, effectiveGap + 0.05, r);
    float ringId = floor(r * ringCount * scale);
    float ringMod = abs(fract(r * ringCount * scale - t * (mod(ringId, 2.0) * 2.0 - 1.0)) - 0.5);
    float ticks = abs(sin(th * tickDensity));
    float line = smoothstep(0.1, 0.0, ringMod) * smoothstep(0.4, 0.0, ticks);
    float audioMod = pow(clamp(audioLow, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.1, 0.8, 1.0) * line * glow * (1.0 + audioMod);
    col *= safeMask;
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = smoothstep(0.02, 0.08, lum) * safeMask * alphaMode;
    gl_FragColor = vec4(col, alpha);
}
