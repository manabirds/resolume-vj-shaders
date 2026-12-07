/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-detail Sci-Fi Mecha & Reactor Core with 2.5D normal lighting",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "gearDetail", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.25, 0.1, 1.0] }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float mapSDF(vec2 p, float t, float beat) {
  float r = length(p);
  float a = atan(p.y, p.x);

  // Inner core pulse
  float dCore = abs(r - (0.22 + 0.04 * beat)) - 0.02;

  // Turbine blades inner
  float blades = 6.0 * gearDetail;
  float dBlades = abs(r - 0.42) - 0.03 + 0.025 * cos(blades * a + t * 3.0);

  // Main toothed mecha gear
  float teeth = 18.0 * gearDetail;
  float gearR = 0.65 + 0.04 * sin(teeth * a - t * 2.0);
  float dGear = abs(r - gearR) - 0.04;

  // Outer reactor chassis & plasma channel
  float dOuter = abs(r - 0.88) - 0.015;
  float notches = 36.0 * gearDetail;
  float dNotch = abs(r - 0.96) - 0.02 + 0.015 * abs(cos(notches * a + t));

  // Combine elements
  float d = min(dCore, min(dBlades, min(dGear, min(dOuter, dNotch))));
  return d;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv /= coreScale;

  float t = TIME * speed;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass * 0.4;
  
  float d = mapSDF(uv, t, beat);
  
  // Compute 2.5D normal via central differences
  vec2 eps = vec2(0.003, 0.0);
  vec3 n = normalize(vec3(
    mapSDF(uv + eps.xy, t, beat) - mapSDF(uv - eps.xy, t, beat),
    mapSDF(uv + eps.yx, t, beat) - mapSDF(uv - eps.yx, t, beat),
    0.025
  ));

  // Orbiting dynamic point light
  vec3 lPos = vec3(0.7 * cos(t * 1.5), 0.7 * sin(t * 1.5), 0.4);
  vec3 vPos = vec3(uv, 0.0);
  vec3 lDir = normalize(lPos - vPos);
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  vec3 hDir = normalize(lDir + viewDir);

  // Lighting components
  float diff = max(dot(n, lDir), 0.0);
  float spec = pow(max(dot(n, hDir), 0.0), specularPower);
  float rim = pow(1.0 - max(dot(n, viewDir), 0.0), 2.5);

  // Structural mask and metallic base
  float edge = smoothstep(0.045, 0.005, abs(d));
  vec3 baseMetal = vec3(0.2, 0.25, 0.3) * (diff * 0.8 + 0.2) + vec3(0.9, 0.95, 1.0) * spec * 1.5;
  vec3 mechCol = baseMetal * edge;

  // Color shifting & reactor energy
  vec3 pCol = primaryColor.rgb;
  vec3 aCol = accentColor.rgb;
  if (hueShift > 0.001) {
    pCol = hsv2rgb(fract(vec3(hueShift, 0.8, 1.0)));
    aCol = hsv2rgb(fract(vec3(hueShift + 0.35, 0.85, 1.0)));
  }

  // Plasma laser glow & scanner line
  float r = length(uv);
  float angle = atan(uv.y, uv.x);
  float sweep = pow(max(0.0, cos(angle - t * 2.5)), 12.0) * smoothstep(1.1, 0.0, r);
  
  float coreGlow = (0.015 / (abs(d) + 0.012)) * glowIntensity;
  float centerPlasma = exp(-r * (4.5 - beat * 1.5)) * (1.2 + audioHigh * 0.8);
  
  vec3 emissive = pCol * (coreGlow + rim * 0.7) + aCol * (sweep * 1.5 + centerPlasma);
  
  // Reticle crosshair lasers
  float reticle = (smoothstep(0.004, 0.0, abs(uv.x)) + smoothstep(0.004, 0.0, abs(uv.y)))
                * smoothstep(0.95, 0.75, r) * smoothstep(0.15, 0.35, r);
  emissive += pCol * reticle * 0.8;

  // Final color assembly
  vec3 finalColor = mechCol + emissive;
  finalColor = clamp(finalColor, 0.0, 1.0);

  // Strict Layer 3 alpha blending rule
  float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(finalColor, alpha);
}