/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Monolith & Heavy Blast Gate",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 0.9 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "neonColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.4 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 rgb2hsv(vec3 c) {
  vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
  vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
  vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
  float d = q.x - min(q.w, q.y);
  float e = 1.0e-10;
  return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float map(vec3 p, float openOffset) {
  vec3 q = p;
  float centralTunnel = length(p.xy) - 0.75;
  q.z = mod(q.z + 1.5, 3.0) - 1.5;
  vec2 gateUV = abs(q.xy) - vec2(openOffset + 0.6, 0.85);
  float gates = max(gateUV.x, gateUV.y);
  float pillars = length(max(abs(q.xy) - vec2(1.25, 1.25), 0.0)) - 0.25;
  float structDist = min(gates, pillars);
  return max(structDist, -centralTunnel);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass * 1.5);
  float openGate = gateWidth + 0.15 * sin(loopTime) + 0.1 * beatPulse;

  vec3 ro = vec3(0.0, 0.0, -mod(TIME * speed * 2.0, 3.0));
  vec3 rd = normalize(vec3(uv, 1.0));

  float t = 0.8;
  float d = 0.0;
  for(int i = 0; i < 36; i++) {
    vec3 p = ro + rd * t;
    d = map(p, openGate);
    if(d < 0.005 || t > 18.0) break;
    t += d * 0.85;
  }

  vec3 col = vec3(0.0);
  if(t < 18.0) {
    vec3 p = ro + rd * t;
    vec2 e = vec2(0.005, 0.0);
    vec3 n = normalize(vec3(
      map(p + e.xyy, openGate) - map(p - e.xyy, openGate),
      map(p + e.yxy, openGate) - map(p - e.yxy, openGate),
      map(p + e.yyx, openGate) - map(p - e.yyx, openGate)
    ));

    vec3 lightPos = vec3(cos(loopTime) * 1.5, sin(loopTime) * 1.5, p.z - 1.0);
    vec3 l = normalize(lightPos - p);
    vec3 v = -rd;
    vec3 h = normalize(l + v);

    float diff = max(dot(n, l), 0.0);
    float spec = pow(max(dot(n, h), 0.0), metallicRoughness);
    float rim = pow(1.0 - max(dot(n, v), 0.0), 3.0);

    vec3 baseColor = vec3(0.12, 0.13, 0.15);
    vec3 neon = neonColor.rgb;
    if(hueShift > 0.001) {
      vec3 hsv = rgb2hsv(neon);
      neon = hsv2rgb(vec3(fract(hsv.x + hueShift), hsv.y, hsv.z));
    }

    float edgeGlow = smoothstep(0.05, 0.0, map(p + n * 0.02, openGate));
    col = baseColor * (diff * 0.7 + 0.1) + vec3(spec * 0.8) + neon * (rim * 1.2 + edgeGlow * 1.5) * glowIntensity;
    col *= exp(-0.08 * t);
  }

  float centerGlow = 0.04 / (length(uv) + 0.1) * glowIntensity * (1.0 + beatPulse * 0.8);
  vec3 nColor = neonColor.rgb;
  if(hueShift > 0.001) {
    vec3 hsv = rgb2hsv(nColor);
    nColor = hsv2rgb(vec3(fract(hsv.x + hueShift), hsv.y, hsv.z));
  }
  col += nColor * centerGlow;
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
