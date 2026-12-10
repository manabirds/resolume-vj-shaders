/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tunnelDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "neonThickness", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "laserBloom", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float zOffset = loopProgress * 2.0;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.4 + audioBass * 0.8);
  
  vec3 col = vec3(0.0);
  float r = length(uv);
  
  for (int i = 0; i < 16; i++) {
    float fi = float(i) * 0.25 * tunnelDensity;
    float z = mod(fi - zOffset, 4.0) + 0.1;
    float scale = 1.0 / z;
    float rotAng = z * twist + sin(loopProgress * 6.2831853) * 0.5;
    mat2 rot = mat2(cos(rotAng), -sin(rotAng), sin(rotAng), cos(rotAng));
    
    vec2 p = rot * (uv * z);
    float d = abs(sdHexagon(p, 0.45 + beat * 0.05)) - neonThickness;
    float gateGlow = (0.012 / (max(d, 0.001) + 0.02)) * laserBloom * (1.0 / (z * 0.8 + 0.5));
    
    vec3 gateCol = mix(vec3(0.0, 0.95, 1.0), vec3(1.0, 0.05, 0.6), fract(fi * 0.35 + hueShift));
    col += gateCol * gateGlow;
  }
  
  vec2 symUV = abs(uv);
  float laser1 = abs(symUV.y - symUV.x * 0.58) - 0.005;
  float laserGlow = 0.008 / (max(laser1, 0.0008) + 0.015);
  col += vec3(0.1, 0.8, 1.0) * laserGlow * laserBloom * 0.7;
  
  col *= 1.0 - smoothstep(1.5, 2.4, r);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
