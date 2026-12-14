/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Infinite Sacred Geometry Mandala & Fractal Wireframe Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "mandalaFold", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "wireGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 6.0 },
    { "NAME": "corePulse", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (corePulse + 0.25 * audioBass);

  // Kaleidoscope folding
  float foldAngle = 6.2831853 / mandalaFold;
  a = mod(a + loopT * 0.5, foldAngle);
  a = abs(a - foldAngle * 0.5);

  vec2 p = vec2(cos(a), sin(a)) * r;

  // Iterative Sacred Geometry fractal ring inversion
  float wireframe = 0.0;
  float scale = 1.0;
  for(int i = 0; i < 5; i++) {
    if(float(i) >= complexity) break;
    p = abs(p) / dot(p, p) - vec2(0.65 + beat * 0.2, 0.45);
    p = mat2(cos(loopT), -sin(loopT), sin(loopT), cos(loopT)) * p;
    float ring = abs(length(p) - 0.45 * scale);
    wireframe += (0.012 / (ring + 0.015)) * (0.8 + 0.4 * audioHigh);
    scale *= 0.75;
  }

  // Golden ratio sacred color cycle
  vec3 mandalaCol = 0.55 + 0.45 * cos(6.2831853 * (r * 0.8 - loopT * 0.25 + hueShift + vec3(0.0, 0.33, 0.67)));
  vec3 finalCol = mandalaCol * wireframe * wireGlow;

  // Concentric perimeter halo rings
  float halo = smoothstep(0.02, 0.0, abs(sin(r * 18.0 - loopT * 3.0))) * 0.4;
  finalCol += vec3(0.9, 0.8, 1.0) * halo;

  // Anti-whiteout depth attenuation
  finalCol *= smoothstep(1.5, 0.15, r);
  gl_FragColor = vec4(clamp(finalCol, 0.0, 1.0), 1.0);
}
