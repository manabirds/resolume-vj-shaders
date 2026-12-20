/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic Neon RGB Glitch Data Stream [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": 0,
      "MAX": 3
    },
    {
      "NAME": "splitWidth",
      "TYPE": "float",
      "DEFAULT": 0.04,
      "MIN": 0.005,
      "MAX": 0.15
    },
    {
      "NAME": "streamDensity",
      "TYPE": "float",
      "DEFAULT": 18,
      "MIN": 4,
      "MAX": 40
    },
    {
      "NAME": "glitchIntensity",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0,
      "MAX": 2
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
float hash1(vec2 p) {
  return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float getSlice(vec2 p, float t) {
  float row = floor(p.y * streamDensity);
  float h = hash1(vec2(row, floor(t * 8.0)));
  float trigger = step(0.65, h) * glitchIntensity;
  float disp = (hash1(vec2(row * 2.0, floor(t * 8.0))) - 0.5) * 0.25 * trigger;
  
  float stream = sin(p.x * 24.0 + t * 12.0 + h * 6.28) * sin(p.y * streamDensity * 3.1415);
  return smoothstep(0.4, 0.98, stream) * step(0.3, h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  float kick = pow(clamp(audioHigh, 0.0, 1.0), 2.5);

  float split = splitWidth * (1.0 + kick * 2.5);
  float r = getSlice(uv + vec2(split, 0.0), t);
  float g = getSlice(uv, t);
  float b = getSlice(uv - vec2(split, 0.0), t);

  vec3 col = vec3(r * 1.4, g * 0.9 + r * 0.2, b * 1.6);
  col += vec3(1.0) * r * g * b * 1.8;

  float scanline = sin(uv.y * 320.0) * 0.15 + 0.85;
  col *= scanline;

  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
