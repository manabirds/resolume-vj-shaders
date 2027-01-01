/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Luminous gas streams spiral inward toward a central singularity under intense rotational torque.",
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
  float t = mod(TIME * uSpeed, 8.0);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  float audioPulse = 1.0 + pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.8;
  float logR = log(max(r, 0.001));
  float pattern = sin(logR * uSpiral - theta * uArms - t * 3.0);
  pattern = pow(1.0 - abs(pattern), 2.5);
  
  vec3 col = mix(vec3(0.0, 0.2, 0.6), vec3(0.0, 0.9, 1.0), pattern);
  col += vec3(0.8, 0.5, 1.0) * (0.05 / (r + 0.05)) * audioPulse;
  col *= uGlow * smoothstep(1.2, 0.1, r);
  
  gl_FragColor = vec4(col, 1.0);
}
