/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Speed EDM Mainstage Neon Hex Gate Tunnel for Layer 3 LED Overlay",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "twistAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define PI 3.14159265359

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.4 + audioBass * 0.6;

  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float zTravel = loopProgress * 8.0;

  vec3 finalColor = vec3(0.0);
  for (int i = 0; i < 7; i++) {
    float fi = float(i);
    float z = mod(fi * (8.0 / 7.0) - zTravel, 8.0);
    if (z < 0.1) continue;

    float scale = 1.0 / z;
    float twist = z * twistAmount * 0.25;
    mat2 rot = mat2(cos(twist), -sin(twist), sin(twist), cos(twist));
    vec2 p = rot * uv * scale;

    float hexDist = abs(sdHexagon(p, 0.45 * (1.0 + beatPulse * 0.2))) - 0.015;
    float thickness = 0.01 * scale;
    float line = smoothstep(thickness, 0.0, hexDist);
    float bloom = exp(-max(hexDist, 0.0) * 24.0) * glowIntensity;

    vec3 cCyan = vec3(0.0, 0.95, 1.0);
    vec3 cMagenta = vec3(1.0, 0.08, 0.7);
    vec3 gateColor = mix(cCyan, cMagenta, fract(fi * 0.3 + loopProgress));

    float depthFade = smoothstep(8.0, 1.5, z) * smoothstep(0.1, 0.6, z);
    finalColor += gateColor * (line * 1.5 + bloom) * depthFade;
  }

  vec2 absUV = abs(uv);
  float fanDist = abs(absUV.y - absUV.x * 0.55);
  float fanBloom = exp(-fanDist * 32.0) * 0.45 * smoothstep(0.0, 0.8, r);
  finalColor += vec3(0.0, 0.8, 1.0) * fanBloom * (1.0 + beatPulse);

  if (hueShift > 0.001) {
    float a = hueShift * 6.2831853;
    mat2 hrot = mat2(cos(a), -sin(a), sin(a), cos(a));
    finalColor.rg = hrot * finalColor.rg;
    finalColor = abs(finalColor);
  }

  float luma = max(finalColor.r, max(finalColor.g, finalColor.b));
  finalColor *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(clamp(finalColor, 0.0, 1.0), alpha);
}
