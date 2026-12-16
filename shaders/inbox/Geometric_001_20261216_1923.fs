/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Geometry Kinetic Mandala Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "iterations", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 7.0 },
    { "NAME": "scaleFactor", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.8, "MAX": 2.0 },
    { "NAME": "lineWidth", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "lineColor", "TYPE": "color", "DEFAULT": [0.2, 0.9, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.35 + audioBass * 0.4;
  float loopProg = mod(TIME * speed * 0.5, 4.0) / 4.0;
  float t = loopProg * 6.2831853;
  
  vec2 p = uv * scaleFactor;
  float rad = length(p);
  float angle = atan(p.y, p.x);
  
  float sym = floor(max(symmetry, 3.0));
  float sector = 6.2831853 / sym;
  angle = mod(angle, sector) - sector * 0.5;
  p = vec2(cos(angle), sin(angle)) * rad;
  
  vec3 accumColor = vec3(0.0);
  float rotAngle = sin(t) * 0.4 + loopProg * 6.2831853 * 0.25;
  mat2 rotM = mat2(cos(rotAngle), -sin(rotAngle), sin(rotAngle), cos(rotAngle));
  
  for (float i = 0.0; i < 7.0; i += 1.0) {
    if (i >= iterations) break;
    p = rotM * (abs(p) - vec2(0.25 + sin(t + i) * 0.08, 0.25 + cos(t * 0.8 + i) * 0.08));
    p *= 1.35;
    
    float d1 = abs(length(p) - (0.35 + beat * 0.06));
    float d2 = abs(max(abs(p.x), abs(p.y)) - 0.28);
    float d = min(d1, d2);
    
    float glow = (lineWidth * 0.8) / (d + lineWidth * 0.6);
    vec3 col = hsv2rgb(vec3(fract(i * 0.18 + hueShift + loopProg * 0.2), 0.85, 1.0));
    accumColor += mix(lineColor.rgb, col, 0.4) * glow * (1.0 - i * 0.12);
  }
  
  accumColor *= glowIntensity * (0.8 + beat * 0.4);
  accumColor = clamp(accumColor, 0.0, 2.0);
  accumColor = accumColor / (accumColor + vec3(1.0)) * 1.35;
  
  float alpha = clamp(max(accumColor.r, max(accumColor.g, accumColor.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(accumColor, alpha);
}
