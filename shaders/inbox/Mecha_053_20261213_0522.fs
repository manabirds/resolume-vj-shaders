/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "coreSize",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.1,
      "MAX": 0.9
    },
    {
      "NAME": "gearDensity",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 4.0,
      "MAX": 24.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.55,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "laserColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
    }
  ]
}*/
mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float core = smoothstep(coreSize + 0.05, coreSize, r);
  float coreRing = abs(r - coreSize) * 20.0;
  coreRing = 1.0 - clamp(coreRing, 0.0, 1.0);
  
  vec2 uvGear = uv * rot(t);
  float aGear = atan(uvGear.y, uvGear.x);
  float gearTooth = sin(aGear * gearDensity);
  float gearMask = smoothstep(0.2, 0.5, r) * smoothstep(0.7, 0.6, r);
  float gear = step(0.2, gearTooth) * gearMask;
  
  vec2 uvGear2 = uv * rot(-t * 1.5);
  float aGear2 = atan(uvGear2.y, uvGear2.x);
  float gearTooth2 = sin(aGear2 * (gearDensity * 0.5));
  float gearMask2 = smoothstep(0.5, 0.6, r) * smoothstep(0.9, 0.85, r);
  float gear2 = step(0.0, gearTooth2) * gearMask2;
  
  float reticleAngle = a + t * 2.0;
  float reticle = step(0.85, sin(reticleAngle * 8.0)) * smoothstep(0.8, 0.95, r);
  
  vec3 col = vec3(0.0);
  vec3 baseColor = laserColor.rgb;
  vec3 altColor = palette(hueShift + 0.3, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
  
  col += baseColor * core * (1.0 + audioBass * 2.0);
  col += altColor * coreRing * (1.5 + beat);
  col += baseColor * gear * 0.8;
  col += altColor * gear2 * 0.8;
  col += vec3(1.0, 0.2, 0.4) * reticle * (1.0 + audioHigh * 1.5);
  
  float pulse = sin(t * 4.0) * 0.5 + 0.5;
  col += baseColor * smoothstep(0.02, 0.0, abs(r - (0.3 + pulse * 0.1))) * 2.0;
  
  col *= glowIntensity;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  
  gl_FragColor = vec4(col, alpha);
}
