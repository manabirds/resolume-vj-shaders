/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 20.0, "MIN": 5.0, "MAX": 50.0 },
    { "NAME": "uGlitchAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(float n) { return fract(sin(n) * 43758.5453); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
  
  float slice = floor((uv.y + sin(t)) * uDensity);
  float shift = (hash(slice + floor(t * 10.0)) - 0.5) * uGlitchAmount * 0.2;
  
  vec2 p = uv + vec2(shift, 0.0);
  float line = step(0.9, fract(p.x * 10.0 + sin(p.y * 20.0 + t)));
  
  vec3 col;
  col.r = line * step(0.1, fract(p.y * 5.0 + t));
  col.g = line * step(0.1, fract(p.y * 5.0 + t + 0.02));
  col.b = line * step(0.1, fract(p.y * 5.0 + t - 0.02));
  
  col *= vec3(0.0, 1.0, 0.8);
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
