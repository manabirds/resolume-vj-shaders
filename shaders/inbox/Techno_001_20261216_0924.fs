/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.2, "MAX": 0.8 },
    { "NAME": "lightPosAngle", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 6.28 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.2, 1.0] }
  ]
}*/
float boxSDF(vec3 p, vec3 b) {
  vec3 d = abs(p) - b;
  return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float sceneMap(vec3 p) {
  // Wrap along Z for seamless 8s loop
  p.z = mod(p.z + 1.0, 2.0) - 1.0;
  // Keep safe empty camera cylinder: length(p.xy) < 1.0 is totally empty
  float wallL = boxSDF(p - vec3(-1.8, 0.0, 0.0), vec3(0.5, 1.5, 0.9));
  float wallR = boxSDF(p - vec3(1.8, 0.0, 0.0), vec3(0.5, 1.5, 0.9));
  float pillarT = boxSDF(p - vec3(0.0, 1.6, 0.0), vec3(1.2, 0.3, 0.4));
  float pillarB = boxSDF(p - vec3(0.0, -1.6, 0.0), vec3(1.2, 0.3, 0.4));
  return min(min(wallL, wallR), min(pillarT, pillarB));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float loopZ = loopProgress * 2.0;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass);

  vec3 ro = vec3(0.0, 0.0, loopZ);
  vec3 rd = normalize(vec3(uv, 1.1));

  float t = 0.0;
  float d = 0.0;
  for (int i = 0; i < 36; i++) {
    vec3 p = ro + rd * t;
    d = sceneMap(p);
    if (d < 0.01 || t > 8.0) break;
    t += d * 0.8;
  }

  vec3 col = vec3(0.02, 0.02, 0.03);
  if (t < 8.0) {
    vec3 p = ro + rd * t;
    vec3 eps = vec3(0.01, 0.0, 0.0);
    vec3 n = normalize(vec3(
      sceneMap(p + eps.xyz) - sceneMap(p - eps.xyz),
      sceneMap(p + eps.zxy) - sceneMap(p - eps.zxy),
      sceneMap(p + eps.yzx) - sceneMap(p - eps.yzx)
    ));

    vec3 lPos = vec3(cos(lightPosAngle) * 0.8, sin(lightPosAngle) * 0.8, loopZ + 0.8);
    vec3 lDir = normalize(lPos - p);
    float diff = max(dot(n, lDir), 0.0);
    float spec = pow(max(dot(reflect(-lDir, n), -rd), 0.0), 16.0);
    vec3 gunmetal = vec3(0.2, 0.22, 0.25) * diff + spec * 0.6;

    // Neon Seam Accents along structural edges
    float seam = smoothstep(0.03, 0.0, abs(sin(p.z * 3.141592)));
    col = gunmetal + laserColor.rgb * seam * laserGlow * (1.2 + beat * 0.8);
    col *= smoothstep(8.0, 1.0, t);
  }

  gl_FragColor = vec4(col, 1.0);
}
