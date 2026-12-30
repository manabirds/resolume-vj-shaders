/*{
  "CREDIT": "VJ.Manabirds / Kiwami VJ-Deck",
  "DESCRIPTION": "Batch 19 Hero: Senbon Torii warp tunnel with vermilion pillars, golden sanctuary pulse, and full-frame 16:9 edge lighting (v3 compliant).",
  "ISFVSN": "2.0",
  "CATEGORIES": ["TORII", "NEO_JAPAN", "TUNNEL", "LAYER4"],
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "LABEL": "Warp Speed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.1,
      "MAX": 4.0
    },
    {
      "NAME": "uGateGlow",
      "LABEL": "Gate Glow",
      "TYPE": "float",
      "DEFAULT": 1.15,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uAudioBass",
      "LABEL": "Audio Bass",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uTilt",
      "LABEL": "Camera Tilt",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": -1.0,
      "MAX": 1.0
    }
  ]
}*/


const float PI = 3.14159265359;


mat2 rot2(float a) {
  float c = cos(a);
  float s = sin(a);
  return mat2(c, -s, s, c);
}


float sdRoundBox(vec3 p, vec3 b, float r) {
  vec3 q = abs(p) - b + vec3(r);
  return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0) - r;
}


float sdTorii(vec3 p) {
  float curveX = sin(p.z * 0.085) * 0.55;
  float curveY = cos(p.z * 0.06) * 0.18;
  vec3 q = p - vec3(curveX, curveY, 0.0);


  float spacing = 2.6;
  q.z = mod(q.z + spacing * 0.5, spacing) - spacing * 0.5;


  vec3 pPillar = vec3(abs(q.x) - 1.55, q.y + 0.1, q.z);
  float dPillar = sdRoundBox(pPillar, vec3(0.16, 1.95, 0.16), 0.04);


  vec3 pNuki = vec3(q.x, q.y - 1.25, q.z);
  float dNuki = sdRoundBox(pNuki, vec3(2.25, 0.12, 0.13), 0.03);


  float arch = (q.x * q.x) * 0.045;
  vec3 pKasagi = vec3(q.x, q.y - 1.72 - arch, q.z);
  float dKasagi = sdRoundBox(pKasagi, vec3(2.55, 0.17, 0.24), 0.04);


  vec3 pTablet = vec3(q.x, q.y - 1.48, q.z);
  float dTablet = sdRoundBox(pTablet, vec3(0.26, 0.22, 0.14), 0.02);


  return min(min(dPillar, dNuki), min(dKasagi, dTablet));
}


float sdFloor(vec3 p) {
  float curveY = cos(p.z * 0.06) * 0.18;
  return p.y + 1.85 - curveY;
}


vec2 mapScene(vec3 p) {
  float dGate = sdTorii(p);
  float dFloor = sdFloor(p);
  if (dGate < dFloor) {
    return vec2(dGate, 0.0);
  }
  return vec2(dFloor, 1.0);
}


vec3 calcNormal(vec3 p) {
  vec2 e = vec2(0.004, 0.0);
  return normalize(vec3(
    mapScene(p + e.xyy).x - mapScene(p - e.xyy).x,
    mapScene(p + e.yxy).x - mapScene(p - e.yxy).x,
    mapScene(p + e.yyx).x - mapScene(p - e.yyx).x
  ));
}


void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;


  float rollAngle = uTilt * 0.35 + sin(TIME * 0.35) * 0.05;
  uv *= rot2(rollAngle);


  float travelZ = TIME * (3.2 * uSpeed + uAudioBass * 0.8);
  vec3 ro = vec3(sin(travelZ * 0.085) * 0.35, -0.15 + cos(travelZ * 0.06) * 0.12, travelZ);
  vec3 rd = normalize(vec3(uv.x, uv.y, 1.15));


  float t = 0.0;
  float matId = -1.0;
  vec3 col = vec3(0.0);
  vec3 glowAccum = vec3(0.0);


  vec3 vermilion = vec3(1.15, 0.14, 0.06);
  vec3 goldCore = vec3(1.35, 0.85, 0.22);
  vec3 cyberCyan = vec3(0.08, 0.72, 0.95);


  for (int i = 0; i < 64; i++) {
    vec3 p = ro + rd * t;
    vec2 h = mapScene(p);
    float d = h.x;


    float gatePulse = 0.85 + 0.35 * sin(p.z * 0.45 - TIME * 4.0) + uAudioBass * 0.65;
    float proximity = exp(-max(d, 0.0) * 6.5) * exp(-t * 0.06);
    if (h.y < 0.5) {
      glowAccum += mix(vermilion, goldCore, 0.35) * proximity * 0.045 * uGateGlow * gatePulse;
    } else {
      glowAccum += cyberCyan * proximity * 0.015;
    }


    if (d < 0.005) {
      matId = h.y;
      break;
    }
    if (t > 42.0) {
      break;
    }
    t += max(d * 0.82, 0.04);
  }


  if (matId >= 0.0) {
    vec3 hitPos = ro + rd * t;
    vec3 n = calcNormal(hitPos);
    vec3 viewDir = -rd;
    vec3 lightDir = normalize(vec3(0.25, 0.65, -0.7));


    float diff = max(dot(n, lightDir), 0.0);
    float fres = pow(1.0 - max(dot(n, viewDir), 0.0), 3.0);
    float fog = exp(-t * 0.055);


    if (matId < 0.5) {
      float topBand = smoothstep(1.25, 1.75, hitPos.y);
      vec3 baseCol = mix(vermilion * 0.75, goldCore * 0.85, topBand * 0.55);
      float rim = fres * (0.9 + uAudioBass * 0.8);
      vec3 lit = baseCol * (0.28 + diff * 0.95) + mix(vermilion, goldCore, 0.6) * rim * uGateGlow;
      col = lit * fog;
    } else {
      float tileX = abs(fract(hitPos.x * 0.85) - 0.5);
      float tileZ = abs(fract(hitPos.z * 0.55) - 0.5);
      float grout = (1.0 - smoothstep(0.02, 0.06, min(tileX, tileZ)));
      float centerLine = (1.0 - smoothstep(0.05, 0.65, abs(hitPos.x - sin(hitPos.z * 0.085) * 0.55)));
      vec3 floorCol = mix(vec3(0.05, 0.06, 0.09), vermilion * 0.55 + goldCore * 0.25, centerLine * 0.75);
      floorCol += cyberCyan * grout * 0.35;
      col = floorCol * (0.35 + diff * 0.5 + fres * 0.95) * fog;
    }
  }


  float horizonDist = length(vec2(rd.x * 0.85, rd.y + 0.05));
  float sanctuaryBeam = exp(-horizonDist * 1.9) * (0.85 + uAudioBass * 0.75) * uGateGlow;
  vec3 bgCol = mix(vec3(0.06, 0.02, 0.05), vec3(0.18, 0.04, 0.08), 1.0 - smoothstep(0.0, 0.9, abs(uv.y)));
  bgCol += goldCore * sanctuaryBeam * 0.95;
  bgCol += vermilion * exp(-abs(uv.y) * 2.2) * 0.35;


  float bgMix = (matId >= 0.0) ? exp(-t * 0.075) : 0.0;
  col = mix(bgCol, col, bgMix) + glowAccum;


  col = 1.0 - exp(-col * 1.28);


  gl_FragColor = vec4(col, 1.0);
}