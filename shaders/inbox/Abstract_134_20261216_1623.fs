/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Saturation Dynamic Neon Plasma Vortex",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "swirlTwist", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "brightBoost", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float loopT = mod(TIME * speed, 8.0) / 8.0 * tau;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x) + swirlTwist * r + loopT;
  
  vec2 warp = vec2(cos(a), sin(a)) * r;
  float v1 = sin(warp.x * 5.0 + loopT);
  float v2 = cos(warp.y * 5.0 - loopT);
  float v3 = sin((warp.x + warp.y) * 4.0 + loopT * 2.0);
  
  float plasma = (v1 + v2 + v3) / 3.0 + audioBass * 0.2;
  
  float hue = fract(plasma * 0.5 + hueShift + r * 0.3);
  vec3 col = hsv2rgb(vec3(hue, colorSaturation, brightBoost));
  col *= (0.8 + 0.2 * sin(r * 20.0 - loopT * 2.0));
  
  gl_FragColor = vec4(col, 1.0);
}
