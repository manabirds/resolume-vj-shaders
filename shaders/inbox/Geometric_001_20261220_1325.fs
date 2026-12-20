/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4 / Main Visual] Infinite Sacred Geometry Tunnel",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uSides", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "uTwist", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioReact", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProg * 6.2831853;
  float boost = pow(clamp(uAudioReact + audioBass, 0.0, 1.0), 2.5) * 0.4;

  float r = length(uv) + 1e-4;
  float a = atan(uv.y, uv.x);

  float seg = 6.2831853 / uSides;
  float polyA = mod(a, seg) - seg * 0.5;
  float polyR = r * cos(polyA);

  float z = 1.0 / polyR + t * 0.5;
  float cellZ = fract(z);
  float ring = abs(cellZ - 0.5);

  float wire = smoothstep(0.08, 0.01, ring) * (0.8 + boost);
  float spoke = smoothstep(0.06, 0.01, abs(polyA)) * (0.6 + boost);

  vec3 col = 0.5 + 0.5 * cos(vec3(0.0, 1.5, 3.0) + z * 0.8 + hueShift * 6.2831853);
  col *= (wire + spoke) * clamp(polyR * 2.0, 0.0, 1.2);
  gl_FragColor = vec4(col, 1.0);
}
