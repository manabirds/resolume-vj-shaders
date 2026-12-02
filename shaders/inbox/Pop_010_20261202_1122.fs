/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Pop festival neon star burst loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "density", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "starSize", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.2, "MAX": 1.2 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdStar5(in vec2 p, in float r, in float rf) {
  const vec2 k1 = vec2(0.80901699437, -0.58778525229);
  const vec2 k2 = vec2(-0.80901699437, -0.58778525229);
  p.x = abs(p.x);
  p -= 2.0 * max(dot(k1, p), 0.0) * k1;
  p -= 2.0 * max(dot(k2, p), 0.0) * k2;
  p.x = abs(p.x);
  p.y -= r;
  vec2 ba = rf * vec2(-k1.y, k1.x) - vec2(0.0, 1.0);
  float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, r);
  return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  float t = TIME * speed;
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  vec3 finalColor = vec3(0.0);
  
  for(float i = 0.0; i < 3.0; i += 1.0) {
    float z = fract(0.333 * i - t * 0.3);
    float scale = exp(z * 3.5);
    float fade = sin(z * 3.1415926);
    
    vec2 st = uv * scale;
    float angle = a + twist * log(r + 0.1) + i * 1.57;
    st = vec2(cos(angle), sin(angle)) * length(st);
    
    float sector = 6.283185 / density;
    float sa = mod(atan(st.y, st.x) + sector * 0.5, sector) - sector * 0.5;
    vec2 p = vec2(cos(sa), sin(sa)) * length(st);
    
    p.x -= 1.2;
    float d = sdStar5(p, starSize, 0.45);
    
    float hue = fract(hueShift + z * 0.4 + i * 0.25 + a * 0.1);
    vec3 col = hsv2rgb(vec3(hue, 0.85, 1.0));
    
    float core = smoothstep(0.02, 0.0, d);
    float glow = exp(-max(0.0, d) * 12.0) * glowIntensity;
    
    finalColor += (col * core + col * glow * 0.6) * fade;
  }
  
  // Subtle background gradient ring
  finalColor += hsv2rgb(vec3(fract(hueShift + r * 0.2 - t * 0.1), 0.9, 0.15)) * (1.0 - smoothstep(0.0, 0.8, r));
  
  // Tonemap to prevent pure white-out
  finalColor = finalColor / (1.0 + finalColor * 0.5);
  
  gl_FragColor = vec4(finalColor, 1.0);
}