/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Mainstage EDM Neon Hexagon Gate Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "tunnelRepeat", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "gateThickness", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.05 },
    { "NAME": "neonBloom", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 2.0 },
    { "NAME": "laserFans", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryNeon", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "secondaryNeon", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.6, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tLoop = mod(TIME * speed, 8.0) / 8.0;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);

  vec3 col = vec3(0.0);
  float count = tunnelRepeat;

  for (float i = 0.0; i < 16.0; i += 1.0) {
    if (i >= count) break;
    float z = fract(i / count - tLoop);
    float scale = exp(-z * 3.5);
    float fade = smoothstep(0.0, 0.15, z) * smoothstep(1.0, 0.5, z);
    vec2 p = uv / max(scale, 0.01);

    float hexD = abs(sdHexagon(p, 0.65)) - gateThickness;
    float beam = smoothstep(gateThickness, 0.0, hexD);
    float bloom = exp(-max(hexD, 0.0) * 40.0) * neonBloom;

    vec3 gateColor = mix(primaryNeon.rgb, secondaryNeon.rgb, fract(i * 0.35 + hueShift));
    col += gateColor * (beam * 1.5 + bloom) * fade * (0.8 + 0.4 * audioBass + 0.3 * beat);
  }

  vec2 symUv = vec2(abs(uv.x), uv.y);
  float laserAng = atan(symUv.y + 0.25, symUv.x);
  float laserLine = abs(sin(laserAng * 12.0 + sin(tLoop * 6.2831853) * 2.0));
  float fan = smoothstep(0.05, 0.0, laserLine) * exp(-length(symUv) * 2.0) * laserFans;
  col += secondaryNeon.rgb * fan * (0.6 + 0.6 * audioHigh);

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
