/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "glowPower", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "reticleSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "coreColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.05, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float a = atan(uv.y, uv.x);

  float t = fract(TIME * speed / 8.0) * 6.2831853;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  // Outer Cog
  float a1 = a + t;
  float teeth1 = cos(a1 * gearTeeth) * 0.035;
  float dGear1 = abs(r - (coreRadius + 0.2 + teeth1)) - 0.015;
  float gearGlow1 = smoothstep(0.02, 0.0, dGear1);

  // Inner Cog (counter-rotating)
  float a2 = a - t * 1.5;
  float teeth2 = cos(a2 * (gearTeeth * 0.75)) * 0.025;
  float dGear2 = abs(r - (coreRadius + 0.08 + teeth2)) - 0.012;
  float gearGlow2 = smoothstep(0.018, 0.0, dGear2);

  // Central Plasma Reactor Core
  float coreDist = r - (coreRadius * (0.65 + beat * 0.15));
  float coreIntensity = smoothstep(0.08, 0.0, coreDist);
  float coreRing = abs(sin(r * 40.0 - t * 4.0)) * smoothstep(coreRadius * 0.9, 0.0, r);

  // Sweeping Targeting Reticle
  float sweepAngle = mod(t * reticleSpeed + 3.14159, 6.2831853) - 3.14159;
  float angleDiff = mod(a - sweepAngle + 6.2831853, 6.2831853);
  float reticle = exp(-angleDiff * 8.0) * smoothstep(coreRadius + 0.35, 0.0, r);

  // 2.5D metallic normal highlight
  vec3 norm = normalize(vec3(uv, max(0.001, 0.3 - r * 0.4)));
  vec3 lightDir = normalize(vec3(cos(t), sin(t), 0.6));
  float spec = pow(max(0.0, dot(norm, lightDir)), 16.0);

  vec3 col = vec3(0.0);
  col += laserColor.rgb * (gearGlow1 * 1.2 + gearGlow2 * 1.0 + reticle * 0.9);
  col += coreColor.rgb * (coreIntensity * 1.8 + coreRing * 1.5 + beat * 0.8);
  col += vec3(spec) * (gearGlow1 + gearGlow2) * 0.6;
  col *= glowPower;

  if (hueShift > 0.001) {
    col = hsv2rgb(vec3(fract(hueShift + 0.55), 0.85, max(col.r, max(col.g, col.b))));
  }

  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
