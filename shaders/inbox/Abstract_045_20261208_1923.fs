/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Vibrant high-saturation psychedelic plasma vortex for background visual.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.5, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed * 0.4 + phase * 0.5;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass * 0.3;
  
  float r = length(uv) * zoom;
  float a = atan(uv.y, uv.x);
  
  a += sin(r * twist - t) * 0.8 + beatPulse;
  
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  float acc = 0.0;
  float weight = 0.5;
  for (int i = 0; i < 6; i++) {
    if (float(i) >= complexity) break;
    float d = length(p + vec2(sin(t + float(i)), cos(t * 0.8 + float(i))));
    acc += sin(d * 8.0 - t * 2.0) * weight;
    p *= 1.5;
    weight *= 0.6;
  }
  
  float val = abs(acc) + (audioHigh * 0.2);
  val = pow(val, 1.2);
  
  vec3 colA = primaryColor.rgb;
  vec3 colB = secondaryColor.rgb;
  
  vec3 baseCol = mix(colA, colB, sin(a * 2.0 + t + val) * 0.5 + 0.5);
  baseCol = mix(baseCol, hsv2rgb(vec3(fract(hueShift + val * 0.3), 0.9, 1.0)), 0.5);
  
  vec3 finalColor = baseCol * (val * glow + 0.2);
  
  // Subtle center vignette for background usability
  finalColor *= smoothstep(0.0, 0.4, r) * 0.5 + 0.5;
  finalColor = clamp(finalColor, 0.0, 1.0);
  
  gl_FragColor = vec4(finalColor, 1.0);
}