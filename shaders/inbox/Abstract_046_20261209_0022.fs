/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.0, 0.6, 1.0] }
  ]
}*/

vec3 palette(in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

mat2 rot2D(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed * 0.4;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  float audioPulse = audioBass * 0.5 + audioVolume * 0.3 + beat * 0.2;

  uv *= zoom;
  float r = length(uv);
  float angle = atan(uv.y, uv.x);

  // Domain twisting & vortex warping
  angle += twist / (r + 0.2) + t * 0.5;
  vec2 p = vec2(cos(angle), sin(angle)) * r;

  vec3 finalColor = vec3(0.0);
  float depthAccum = 0.0;

  // Iterative plasma layers
  for (float i = 0.0; i < 8.0; i++) {
    if (i >= complexity) break;
    float iter = i + 1.0;
    p = abs(p) / clamp(dot(p, p), 0.1, 1.0) - vec2(0.6 + sin(t * 0.3) * 0.1);
    p *= rot2D(t * 0.2 + iter);
    
    float d = length(p);
    float val = sin(d * 8.0 + t * 3.0 + iter);
    val = abs(val);
    val = pow(0.015 / max(val, 0.001), 1.2);
    
    float colorOffset = iter * 0.15 + hueShift + t * 0.1;
    vec3 col = mix(primaryColor.rgb, secondaryColor.rgb, sin(colorOffset * 6.28) * 0.5 + 0.5);
    col = palette(colorOffset, col, vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
    
    finalColor += col * val * (1.0 + audioPulse);
    depthAccum += val;
  }

  // Vignette & central depth void
  finalColor *= smoothstep(0.05, 0.4, r);
  finalColor *= glowIntensity;

  // High-contrast tonemapping to prevent pure whiteout
  finalColor = finalColor / (1.0 + finalColor * 0.5);
  finalColor = pow(finalColor, vec3(1.1));

  gl_FragColor = vec4(finalColor, 1.0);
}