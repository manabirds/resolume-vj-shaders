/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-saturation Dynamic Neon Plasma Vortex and Aurora waves",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "waveDetail", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.6, "MAX": 1.8 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryGlow", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.6, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  float tLoop = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float pulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.25 + audioBass * 0.3;

  vec2 tCircle = vec2(cos(tLoop), sin(tLoop));
  float rot = a + twist * r - tLoop * 0.5;

  vec2 p = vec2(cos(rot), sin(rot)) * r * waveDetail;
  p += tCircle * 0.6;

  float v1 = sin(p.x + tLoop);
  float v2 = sin(p.y + tCircle.y);
  float v3 = sin(p.x + p.y + tCircle.x * 2.0);
  float plasma = (v1 + v2 + v3) / 3.0;

  float ribbon = sin(r * 12.0 - tLoop * 2.0 + plasma * 4.0);
  ribbon = pow(abs(ribbon), 4.0) * (1.2 + pulse);

  float h = fract(hueShift + plasma * 0.4 + r * 0.3);
  vec3 spectral = 0.5 + 0.5 * cos(6.2831853 * (h + vec3(0.0, 0.33, 0.67)));

  vec3 col = mix(primaryGlow.rgb * ribbon, spectral, 0.6) * saturation;
  col = pow(col, vec3(contrast));
  col *= smoothstep(0.0, 0.12, r);

  gl_FragColor = vec4(clamp(col, 0.0, 1.5), 1.0);
}
