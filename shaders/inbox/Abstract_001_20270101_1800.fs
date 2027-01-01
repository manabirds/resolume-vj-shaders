/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Swirling high-saturation neon plasma vortexes spiral inward through fast-flowing iridescent liquid ribbons.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uTwist",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uHueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float r = length(uv);
    float a = atan(uv.y, uv.x) + r * uTwist - t;
    vec2 p = vec2(cos(a), sin(a)) * r * uScale;
    float wave = sin(p.x + t) + cos(p.y - t) + sin(p.x * p.y + t);
    vec3 col = 0.5 + 0.5 * cos(wave * vec3(1.0, 1.2, 1.4) + uHueShift * 6.283 + vec3(0.0, 2.0, 4.0));
    col *= (1.5 - r);
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
