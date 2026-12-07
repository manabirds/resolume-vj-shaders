/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "EDM Festival Neon Hex Gate Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "tunnelTwist", "TYPE": "float", "DEFAULT": 0.6, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "beamSpread", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] }
  ]
}*/

mat2 rot(float a) {
  float s = sin(a), c = cos(a);
  return mat2(c, -s, s, c);
}

float hexDist(vec2 p) {
  p = abs(p);
  return max(abs(p.y), dot(p, vec2(0.8660254, 0.5)));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  float bass = audioBass * 0.4 + beatPulse * 0.3;
  float time = TIME * speed * 2.0 + (phase * 0.5);

  vec3 col = vec3(0.0);
  
  // Laser fan rays in background
  vec2 rayUv = uv;
  float ang = atan(rayUv.y, abs(rayUv.x) + 0.001);
  float rayRad = length(rayUv);
  float fan = sin(ang * 16.0 + time * 0.5) * 0.5 + 0.5;
  fan = pow(fan, 6.0) * smoothstep(1.5, 0.1, rayRad);
  vec3 fanCol = mix(primaryColor.rgb, secondaryColor.rgb, 0.5 + 0.5 * sin(ang * 4.0 + time));
  col += fanCol * fan * 0.45 * glowIntensity;

  // Tunnel perspective slicing
  const int GATES = 24;
  float stepZ = 1.0 / float(GATES);
  
  for (int i = 1; i <= GATES; i++) {
    float fi = float(i);
    float z = fract(fi * stepZ - time * 0.25 * gateDensity);
    float depth = z * 8.0 + 0.15;
    
    // 2.5D coordinate at depth
    vec2 p = uv * depth;
    
    // Twist and sway with depth
    float twist = tunnelTwist * (1.0 - z) * 1.5 + sin(time * 0.8 + depth * 0.3) * 0.2;
    p = rot(twist) * p;
    
    // Mirror symmetry
    p.x = abs(p.x);
    
    // Hexagonal gate distance
    float scale = (1.4 + bass * 0.35) * beamSpread;
    float d = abs(hexDist(p) - scale);
    
    // Gate corner accent spikes
    float dSpike = abs(hexDist(rot(0.5235988) * p) - scale * 0.85);
    d = min(d, dSpike * 1.2);
    
    // Volumetric glow calculation (inverse falloff)
    float glow = 0.025 / (d * d * 18.0 + 0.015);
    glow *= smoothstep(8.0, 0.8, depth); // Fade far gates
    glow *= smoothstep(0.0, 0.4, depth); // Fade ultra close to avoid clipping
    
    // Color cycling along depth
    float colRatio = fract(z * 1.5 + hueShift + time * 0.1);
    vec3 gateColor = mix(primaryColor.rgb, secondaryColor.rgb, smoothstep(0.2, 0.8, colRatio));
    
    // Core beam brightness boost
    float core = smoothstep(0.035, 0.0, d) * smoothstep(7.0, 0.5, depth);
    
    vec3 light = (gateColor * glow * glowIntensity) + (vec3(1.0) * core * (0.8 + bass * 0.5));
    col += light * (1.0 + beatPulse * 0.4);
  }

  // Central high-speed core light
  float coreDot = 0.015 / (length(uv) + 0.02);
  col += primaryColor.rgb * coreDot * (0.4 + bass * 0.6) * glowIntensity;

  // Tone-mapping / soft highlight compression (anti-whiteout)
  col = col / (1.0 + col * 0.45);
  col = pow(col, vec3(0.92));

  gl_FragColor = vec4(col, 1.0);
}