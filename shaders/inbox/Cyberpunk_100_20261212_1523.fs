/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mainstage Neon Laser Fan Array",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "beamCount", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 15.0 },
    { "NAME": "fanSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.6 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.85, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float lineDist(vec2 p, vec2 a, vec2 b) {
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  // Seamless 8-second time cycle
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float anglePhase = loopProg * 6.2831853;
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass * 0.4;

  vec3 col = vec3(0.0);

  // Mirror symmetry
  vec2 p = vec2(abs(uv.x), uv.y);
  
  // Concert stage origin positions (bottom-center left and right)
  vec2 emitter1 = vec2(0.2, -0.65);
  vec2 emitter2 = vec2(0.65, -0.65);

  int beams = int(clamp(beamCount, 3.0, 15.0));
  for (int i = 0; i < 12; i++) {
    if (i >= beams) break;
    float fi = float(i) / float(beams - 1);
    
    // Oscillating laser fan trajectories with seamless wrap
    float sweep = sin(anglePhase + fi * 3.14159) * fanSpread;
    vec2 target1 = vec2(0.05 + fi * 0.9, 0.75 + sweep * 0.3);
    vec2 target2 = vec2(0.9 - fi * 0.8, 0.75 - sweep * 0.3);

    float d1 = lineDist(p, emitter1, target1);
    float d2 = lineDist(p, emitter2, target2);

    // Thick volumetric beam profile with core & neon aura
    float core1 = 0.0035 / (d1 * d1 * 120.0 + 0.004);
    float aura1 = 0.015 / (d1 + 0.035);
    float core2 = 0.0035 / (d2 * d2 * 120.0 + 0.004);
    float aura2 = 0.015 / (d2 + 0.035);

    vec3 c1 = mix(primaryColor.rgb, secondaryColor.rgb, fi);
    vec3 c2 = mix(secondaryColor.rgb, primaryColor.rgb, fi);

    col += c1 * (core1 + aura1 * 0.7) * (0.8 + beatPulse * 0.5);
    col += c2 * (core2 + aura2 * 0.7) * (0.8 + beatPulse * 0.5);
  }

  // Center strobe diamond emitter light burst
  float centerE = length(vec2(p.x, p.y + 0.65));
  col += primaryColor.rgb * (0.04 / (centerE + 0.08)) * (1.0 + beatPulse);

  // Hue shift transformation
  if (hueShift > 0.01) {
    float a = hueShift * 6.2831853;
    mat3 rotHue = mat3(0.299, 0.587, 0.114, 0.299, 0.587, 0.114, 0.299, 0.587, 0.114) +
                  cos(a) * mat3(0.701, -0.587, -0.114, -0.299, 0.413, -0.114, -0.300, -0.588, 0.886) +
                  sin(a) * mat3(-0.168, -0.330, 0.497, -0.328, 0.035, 0.292, 1.250, -1.050, -0.203);
    col = clamp(rotHue * col, 0.0, 2.0);
  }

  col *= glowIntensity;
  
  // Clean additive alpha using max channel rule (Rule #10)
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
