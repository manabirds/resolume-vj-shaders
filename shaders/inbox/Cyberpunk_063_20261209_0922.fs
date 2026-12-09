/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "EDM Mainstage High-Speed Neon Gate Tunnel",
  "CREDIT": "Resolume VJ Shaders",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "gateTwist", "TYPE": "float", "DEFAULT": 0.4, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.65, 1.0] },
    { "NAME": "laserBeams", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/

vec3 rotateZ(vec3 v, float a) {
  float s = sin(a), c = cos(a);
  return vec3(c * v.x - s * v.y, s * v.x + c * v.y, v.z);
}

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  float animTime = TIME * speed * 2.5 + phase * 0.5;
  
  vec3 ro = vec3(0.0, 0.0, animTime);
  vec3 rd = normalize(vec3(uv, 1.05 - 0.15 * beatPulse));
  
  vec3 col = vec3(0.0);
  float spacing = 2.0 / gateDensity;
  
  for (int i = 1; i <= 24; i++) {
    float fi = float(i);
    float zPlane = floor(ro.z / spacing) * spacing + fi * spacing;
    float dist = (zPlane - ro.z) / rd.z;
    
    if (dist > 0.0) {
      vec3 p = ro + rd * dist;
      float twist = p.z * gateTwist * 0.4;
      p = rotateZ(p, twist);
      
      float hexR = 1.35 + 0.12 * sin(p.z * 1.5 + animTime * 0.8);
      float dHex = abs(sdHexagon(p.xy, hexR)) - 0.025;
      
      float gateId = floor(p.z / spacing);
      float mixRatio = 0.5 + 0.5 * sin(gateId * 1.1 + animTime);
      vec3 baseCol = mix(primaryColor.rgb, secondaryColor.rgb, mixRatio);
      
      if (hueShift > 0.001) {
        baseCol = hsv2rgb(fract(vec3(hueShift, 0.9, 1.0)) * baseCol);
      }
      
      float core = smoothstep(0.025, 0.0, dHex);
      float bloom = 0.012 / (max(dHex, 0.003) + 0.015);
      float fog = clamp(1.0 - (dist / (24.0 * spacing)), 0.0, 1.0);
      fog = pow(fog, 1.4);
      
      col += (baseCol * core * 1.8 + baseCol * bloom * glowIntensity) * fog;
    }
  }
  
  // Volumetric concert laser beams shooting outward
  if (laserBeams > 0.01) {
    float ang = atan(uv.y, uv.x);
    float rad = length(uv);
    float beams = pow(0.5 + 0.5 * cos(ang * 8.0 - TIME * speed * 3.0), 16.0);
    float beamFalloff = smoothstep(0.1, 0.9, rad) * (1.0 / (rad + 0.2));
    vec3 laserCol = mix(secondaryColor.rgb, primaryColor.rgb, 0.5 + 0.5 * sin(ang * 4.0));
    col += laserCol * beams * beamFalloff * laserBeams * (0.6 + 0.4 * audioHigh) * 0.8;
  }
  
  // Soft highlight compression & tone preservation
  col = col / (1.0 + col * 0.35);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.35, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}