/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "starDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "zoomSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.4 },
    { "NAME": "rotationSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/

#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdStar5(in vec2 p, in float r, in float rf) {
  const vec2 k1 = vec2(0.80901699437, -0.58778525229);
  const vec2 k2 = vec2(-0.80901699437, 0.58778525229);
  p.x = abs(p.x);
  p -= 2.0 * max(dot(k1, p), 0.0) * k1;
  p -= 2.0 * max(dot(k2, p), 0.0) * k2;
  p.x = abs(p.x);
  p.y -= r;
  vec2 ba = rf * vec2(-k1.y, k1.x) - vec2(0.0, 1.0);
  float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, r);
  return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

float hash21(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(p.x * p.y);
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;
  
  vec3 finalColor = vec3(0.0);
  float baseAngle = atan(st.y, st.x);
  float len = length(st);
  
  for (float i = 1.0; i <= 4.0; i += 1.0) {
    float layerScale = i * 2.0 * starDensity;
    float z = fract(-t * zoomSpeed * 0.2 + i * 0.25);
    float radius = z * 1.8;
    float fade = smoothstep(0.0, 0.3, z) * smoothstep(1.8, 0.8, z);
    
    float angle = baseAngle + t * rotationSpeed * (mod(i, 2.0) == 0.0 ? 1.0 : -1.0);
    vec2 pos = vec2(cos(angle), sin(angle)) * (len - radius * 0.5);
    
    vec2 gridPos = pos * layerScale;
    vec2 id = floor(gridPos);
    vec2 gv = fract(gridPos) - 0.5;
    
    float n = hash21(id + i * 10.0);
    float starSize = mix(0.08, 0.22, n);
    
    // Rotate individual star
    float starRot = t * (n - 0.5) * 4.0;
    mat2 rotMat = mat2(cos(starRot), -sin(starRot), sin(starRot), cos(starRot));
    vec2 rotatedGv = rotMat * (gv - (vec2(hash21(id), hash21(id + 1.0)) - 0.5) * 0.4);
    
    float d = sdStar5(rotatedGv, starSize, 0.45);
    
    float sharpStar = smoothstep(0.01, -0.01, d);
    float glow = exp(-max(d, 0.0) * 12.0) * glowIntensity;
    
    vec3 col = hsv2rgb(vec3(fract(hueShift + n + i * 0.2 + t * 0.05), 0.85, 1.0));
    finalColor += (sharpStar * vec3(1.0) + glow * col) * fade * (1.2 / i);
  }
  
  // Subtle central burst glow
  float centerGlow = exp(-len * 3.0) * 0.3 * glowIntensity;
  finalColor += hsv2rgb(vec3(hueShift + t * 0.1, 0.8, 1.0)) * centerGlow;
  
  // Soft highlight compression
  finalColor = finalColor / (1.0 + finalColor * 0.5);
  
  gl_FragColor = vec4(finalColor, 1.0);
}