/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High Saturation Neon Plasma Vortex Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "swirlTwist", "TYPE": "float", "DEFAULT": 3.5, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "saturation", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 1.8 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.05, 0.8, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.55, 1.0] },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  // Perfectly seamless 8-second time cycle
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopAngle = loopProg * 6.2831853;
  vec2 tCirc = vec2(cos(loopAngle), sin(loopAngle));

  // Logarithmic spiral vortex coordinates
  float spiral = a + log(r + 0.01) * swirlTwist - loopAngle;
  
  // Domain warped plasma harmonics
  vec2 p = vec2(cos(spiral), sin(spiral)) * (r * 3.0);
  p += tCirc * 0.8;

  float p1 = sin(p.x * 2.0 + tCirc.y * 3.0);
  float p2 = cos(p.y * 2.0 + tCirc.x * 3.0);
  float p3 = sin((p.x + p.y) * 2.5 + loopAngle * 2.0 + phase * 6.2831853);
  float plasma = (p1 + p2 + p3) * 0.333;
  plasma += audioBass * 0.4 * sin(r * 10.0 - loopAngle * 2.0);

  // Vivid high-saturation color gradient mapping
  vec3 c1 = primaryColor.rgb;
  vec3 c2 = secondaryColor.rgb;
  vec3 c3 = vec3(0.95, 0.85, 0.15);

  vec3 col = mix(c1, c2, smoothstep(-0.6, 0.6, plasma));
  col = mix(col, c3, pow(max(plasma, 0.0), 3.0) * 0.8);

  // Center vortex suction glow
  float vortexEye = 0.035 / (r + 0.08);
  col += c2 * vortexEye * (1.0 + audioBass * 0.6);
  
  // Outer edge vignette falloff to maintain contrast
  col *= smoothstep(1.3, 0.4, r);

  // Hue shift transformation
  if (hueShift > 0.01) {
    float h = hueShift * 6.2831853;
    mat3 rotHue = mat3(0.299, 0.587, 0.114, 0.299, 0.587, 0.114, 0.299, 0.587, 0.114) +
                  cos(h) * mat3(0.701, -0.587, -0.114, -0.299, 0.413, -0.114, -0.300, -0.588, 0.886) +
                  sin(h) * mat3(-0.168, -0.330, 0.497, -0.328, 0.035, 0.292, 1.250, -1.050, -0.203);
    col = clamp(rotHue * col, 0.0, 2.0);
  }

  col = clamp(col * glowIntensity * saturation, 0.0, 1.0);
  gl_FragColor = vec4(col, 1.0);
}
