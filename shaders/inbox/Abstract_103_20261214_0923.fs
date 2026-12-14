/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "plasmaScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowBoost", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.5 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * 0.785398163;
  vec2 tCirc = vec2(cos(t), sin(t));
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.2 + 0.8 * audioBass);
  
  // Polar coordinate domain warp
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  vec2 p = uv * plasmaScale;
  // Domain warping iterations
  for (int i = 1; i <= 3; i++) {
    float fi = float(i);
    p += vec2(
      sin(p.y * fi + tCirc.x * 2.0 + beat * 0.2),
      cos(p.x * fi + tCirc.y * 2.0 + beat * 0.2)
    ) * (warpStrength / fi);
  }
  
  // Vortex spiral blending
  float stream = sin(p.x + p.y + a * 3.0 - t * 2.0);
  float bands = cos(r * 8.0 - t * 3.0 + p.x * 0.5);
  
  float plasmaVal = 0.5 + 0.5 * (stream * 0.6 + bands * 0.4);
  float hue = fract(hueShift + plasmaVal * 0.6 + r * 0.2 + tCirc.x * 0.1);
  vec3 col = hsv2rgb(vec3(hue, colorSaturation, clamp(plasmaVal * 1.2 + glowBoost * 0.4, 0.0, 1.2)));
  
  // Center suppression for layer 2 readability
  col *= smoothstep(0.08, 0.35, r) * 1.1;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
