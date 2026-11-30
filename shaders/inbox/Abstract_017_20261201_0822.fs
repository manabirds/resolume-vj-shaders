/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Vibrant neon liquid vortex background layer",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "vortexTwist", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "detailScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "darkness", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.9 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float noise(vec2 p) {
  return sin(p.x) * sin(p.y);
}

float fbm(vec2 p) {
  float f = 0.0;
  float w = 0.5;
  for (int i = 0; i < 4; i++) {
    f += w * (noise(p) * 0.5 + 0.5);
    p *= 2.02;
    w *= 0.5;
  }
  return f;
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed * 0.4;
  
  float r = length(st);
  float a = atan(st.y, st.x);
  
  // Vortex distortion
  float twist = vortexTwist * exp(-r * 1.5);
  a += twist * sin(r * 8.0 - t * 2.0);
  
  vec2 uv = vec2(cos(a), sin(a)) * r * detailScale;
  
  // Domain warping
  vec2 q = vec2(fbm(uv + vec2(0.0, 0.0)), fbm(uv + vec2(5.2, 1.3)));
  vec2 rVec = vec2(fbm(uv + 4.0 * q + vec2(1.7 - t, 9.2 + t)), fbm(uv + 4.0 * q + vec2(8.3 + t, 2.8 - t)));
  float f = fbm(uv + 4.0 * rVec);
  
  // Color synth
  vec3 col = hsv2rgb(vec3(f + hueShift + t * 0.1, colorSaturation, glowIntensity));
  
  // Accent dynamic ribbons
  float ribbon = smoothstep(0.0, 0.8, sin((rVec.x + rVec.y) * 6.0 + t * 3.0));
  col += hsv2rgb(vec3(f * 0.5 + hueShift + 0.3, 0.9, 1.0)) * ribbon * glowIntensity;
  
  // Contrast and Vignette to keep edges and center clean
  col *= pow(f, 2.0) * 2.0;
  col = mix(vec3(0.0), col, smoothstep(1.2, darkness, r));
  
  // Compression to prevent blown out white
  col = col / (1.0 + col * 0.5);
  
  gl_FragColor = vec4(col, 1.0);
}