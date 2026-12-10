/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 },
    { "NAME": "metalSpecular", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.12, 1.0] }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
  float slide = sin(loopT) * 0.25;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + audioBass * 0.7);
  
  vec2 p = abs(uv);
  float pillar = sdBox(p - vec2(gateWidth + 0.18 + abs(slide) * 0.1, 0.0), vec2(0.08, 0.8));
  float beamH = sdBox(uv - vec2(0.0, 0.35), vec2(0.7, 0.04));
  float beamB = sdBox(uv - vec2(0.0, -0.35), vec2(0.7, 0.04));
  float structDist = min(pillar, min(beamH, beamB));
  
  vec3 lightPos = vec3(cos(loopT * 1.5) * 0.8, sin(loopT) * 0.5, 0.7);
  vec3 p3d = vec3(uv, clamp(-structDist, 0.0, 0.06));
  vec3 N = normalize(vec3(dFdx(p3d.z), dFdy(p3d.z), 0.02));
  vec3 L = normalize(lightPos - p3d);
  vec3 V = vec3(0.0, 0.0, 1.0);
  vec3 H = normalize(L + V);
  
  float diff = max(dot(N, L), 0.0);
  float spec = pow(max(dot(N, H), 0.0), 40.0) * metalSpecular;
  
  vec3 gunmetal = vec3(0.18, 0.2, 0.22) * diff + spec * vec3(0.9, 0.95, 1.0);
  vec3 col = gunmetal * smoothstep(0.005, -0.005, structDist);
  
  float slit = abs(uv.x) - (0.005 + beat * 0.005);
  float laserBeam = 0.006 / (max(abs(slit), 0.0008) + 0.012);
  vec3 laserCol = mix(accentColor.rgb, vec3(0.1, 0.9, 1.0), hueShift) * laserIntensity;
  col += laserBeam * laserCol;
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
