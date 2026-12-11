/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-Impact EDM Mainstage 3D Neon Gate Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "gateRepeat", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "bloomPower", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "twistAmount", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "cyanGlow", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "magentaGlow", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.6, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * speed, 8.0) / 8.0;
  float loopZ = loopProg * 6.0;
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);

  vec3 col = vec3(0.0);
  float numLayers = 16.0;

  for (float i = 1.0; i <= 16.0; i += 1.0) {
    float z = mod(i * 0.375 - loopZ, 6.0) + 0.25;
    float pScale = 1.0 / z;
    float rot = sin(z * twistAmount + loopProg * 6.2831853) * 0.5;
    float c = cos(rot);
    float s = sin(rot);
    vec2 rotUV = mat2(c, -s, s, c) * uv;
    vec2 p = rotUV * pScale;

    float hex = abs(sdHexagon(p, 1.2 + beat * 0.2));
    float beamW = 0.04 * pScale;
    float gateBeam = smoothstep(beamW, 0.0, hex);
    float gateGlow = exp(-hex * (12.0 / pScale));

    float floorDist = abs(p.y + 1.2);
    float floorGrid = smoothstep(0.06, 0.0, floorDist) * smoothstep(0.1, 0.0, abs(fract(p.x * 2.0) - 0.5));

    float colRatio = fract(z * 0.2 + hueShift);
    vec3 beamCol = mix(cyanGlow.rgb, magentaGlow.rgb, colRatio);
    float fog = smoothstep(6.0, 1.0, z);

    col += (gateBeam * 1.5 + gateGlow * 0.7 * bloomPower) * beamCol * fog;
    col += floorGrid * beamCol * fog * 0.8;
  }

  vec3 centerCore = cyanGlow.rgb * smoothstep(0.2, 0.0, length(uv)) * (0.8 + beat);
  col += centerCore;

  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
