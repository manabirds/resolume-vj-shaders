/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Techno Brutalist Metal Gate Loop",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gateSpacing", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 5.0 },
    { "NAME": "metalRoughness", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "neonIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "cameraShake", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rotateZ(vec3 p, float a) {
  float c = cos(a), s = sin(a);
  return vec3(c * p.x - s * p.y, s * p.x + c * p.y, p.z);
}

float sdBox(vec3 p, vec3 b) {
  vec3 q = abs(p) - b;
  return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

// 8.0-second seamless loop progress
float mapScene(vec3 p, out float matID, float loopProg) {
  // Infinite tunnel repetition in Z
  float zPeriod = 3.0;
  float zIndex = floor((p.z + 0.5 * zPeriod) / zPeriod);
  vec3 q = p;
  q.z = mod(p.z + 0.5 * zPeriod, zPeriod) - 0.5 * zPeriod;

  // Central tunnel is safely kept clear (radius >= 1.0)
  float tunnelClearance = length(q.xy);
  
  // Gate opening linked to beat and seamless loop
  float openAngle = sin(loopProg * 6.2831853 + zIndex * 0.8) * 0.5 + 0.5;
  openAngle += audioBass * 0.3;

  // Interlocking Brutalist Columns (Left / Right Pillars)
  vec3 pPillar = q;
  pPillar.x = abs(pPillar.x) - (1.6 + openAngle * 0.4);
  float pillars = sdBox(pPillar, vec3(0.5, 2.8, 0.45));

  // Crossbeams / Sliders (Top / Bottom)
  vec3 pBeam = q;
  pBeam.y = abs(pBeam.y) - (1.7 + openAngle * 0.3);
  float beams = sdBox(pBeam, vec3(2.2, 0.35, 0.35));

  // Wireframe / Neon edge rail
  vec3 pRail = q;
  pRail.xy = abs(pRail.xy) - vec2(1.15, 1.15);
  float rail = sdBox(pRail, vec3(0.06, 0.06, zPeriod * 0.5));

  float dBrutal = min(pillars, beams);
  if (rail < dBrutal) {
    matID = 1.0; // Neon edge
    return rail;
  } else {
    matID = 0.0; // Brutalist Gunmetal
    return dBrutal;
  }
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  
  // Perfectly looped time & travel
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float zTravel = loopProg * 3.0; // exactly 1 repeat cell per loop
  
  vec3 ro = vec3(0.0, 0.0, zTravel);
  // Safe slight sway
  ro.xy += vec2(sin(loopProg * 6.2831853), cos(loopProg * 6.2831853)) * 0.1 * cameraShake;
  vec3 rd = normalize(vec3(uv, 1.2));

  float tDist = 0.5;
  float matID = 0.0;
  float hitMat = 0.0;
  bool hit = false;

  for (int i = 0; i < 38; i++) {
    vec3 p = ro + rd * tDist;
    float d = mapScene(p, matID, loopProg);
    if (d < 0.005) {
      hit = true;
      hitMat = matID;
      break;
    }
    tDist += d;
    if (tDist > 16.0) break;
  }

  vec3 col = vec3(0.015, 0.018, 0.022); // deep dark industrial abyss
  
  if (hit) {
    vec3 p = ro + rd * tDist;
    // Quick normal calculation
    vec2 e = vec2(0.006, -0.006);
    float dummy;
    vec3 n = normalize(e.xyy * mapScene(p + e.xyy, dummy, loopProg) +
                       e.yyx * mapScene(p + e.yyx, dummy, loopProg) +
                       e.yxy * mapScene(p + e.yxy, dummy, loopProg) +
                       e.xxx * mapScene(p + e.xxx, dummy, loopProg));

    if (hitMat > 0.5) {
      // Neon Edge
      vec3 nCol = neonColor.rgb;
      float h = hueShift * 6.28318;
      nCol = cos(h + vec3(0.0, 2.0, 4.0)) * 0.5 + 0.5;
      col = nCol * (2.2 * neonIntensity + audioHigh * 1.5);
    } else {
      // Brutalist brushed metal lighting
      vec3 lightPos = vec3(sin(loopProg * 6.2831853) * 1.2, cos(loopProg * 6.2831853) * 1.2, p.z - 1.0);
      vec3 lDir = normalize(lightPos - p);
      float diff = max(dot(n, lDir), 0.0);
      vec3 hVec = normalize(lDir - rd);
      float spec = pow(max(dot(n, hVec), 0.0), 32.0 / metalRoughness);
      float rim = pow(1.0 - max(dot(-rd, n), 0.0), 3.0);
      
      vec3 metalBase = vec3(0.18, 0.20, 0.22);
      col = metalBase * (0.2 + diff * 0.8) + vec3(0.9, 0.95, 1.0) * spec * 0.6;
      col += neonColor.rgb * rim * 0.45;
    }
    // Depth fog
    col *= exp(-0.15 * tDist);
  }
  
  // Subtle central laser beam
  float beamDist = length(uv);
  col += neonColor.rgb * (0.012 / (beamDist + 0.04)) * (0.8 + audioBass * 0.6);

  gl_FragColor = vec4(col, 1.0);
}
