/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A dense logarithmic spiral plasma vortex pulls luminous gas streams toward a blazing central core with intense centripetal acceleration and color shift.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uArms",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 2.0,
      "MAX": 8.0
    },
    {
      "NAME": "uSpiral",
      "TYPE": "float",
      "DEFAULT": 3.5,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.3,
      "MIN": 0.4,
      "MAX": 2.8
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float spiralCoord = log(max(r, 0.001)) * uSpiral - theta * uArms + t;
  
  float n = 0.0;
  float amp = 1.0;
  float freq = 1.0;
  for (int i = 0; i < 4; i++) {
    float rotAngle = float(i) * 0.785398 + t * 0.2;
    vec2 p = uv * mat2(cos(rotAngle), -sin(rotAngle), sin(rotAngle), cos(rotAngle)) * freq;
    n += abs(sin(spiralCoord * freq + p.x * 3.0));
    freq *= 1.8;
  }
  n = pow(1.0 - clamp(n * 0.25, 0.0, 1.0), 2.5);
  
  vec3 col = vec3(0.0);
  vec3 cCyan = vec3(0.0, 0.9, 1.0);
  vec3 cSapphire = vec3(0.05, 0.15, 0.6);
  vec3 cViolet = vec3(0.4, 0.1, 0.8);
  vec3 cGold = vec3(1.0, 0.7, 0.2);
  
  col += mix(cSapphire, cCyan, n) * uGlow;
  col += cViolet * (1.0 - smoothstep(0.0, 0.5, r));
  col += cGold * audio * smoothstep(0.4, 0.0, r);
  
  col *= smoothstep(0.8, 0.1, r);
  gl_FragColor = vec4(col, 1.0);
}
