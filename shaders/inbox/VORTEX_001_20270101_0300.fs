/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A logarithmic spiral plasma vortex fills the frame with high-speed swirling energy arms converging into a brilliant central singularity.",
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
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioMod = pow(clamp(audioBass + uAudioLow, 0.0, 1.0), 2.5);
    
    float logR = log(max(r, 0.001));
    float spiralPhase = logR * uSpiral - theta * uArms + t + audioMod * 2.0;
    
    float n = 0.0;
    float amp = 1.0;
    for (int i = 0; i < 4; i++) {
        n += amp * cos(spiralPhase * float(i + 1) + t);
        amp *= 0.5;
    }
    float plasma = pow(1.0 - abs(n / 2.0), 2.5) * uGlow;
    
    vec3 col = vec3(0.0);
    col += vec3(0.05, 0.6, 0.9) * plasma;
    col += vec3(0.4, 0.1, 0.8) * pow(r, 0.5) * uGlow;
    col += vec3(1.0, 0.8, 0.3) * smoothstep(0.4, 0.0, r) * (1.0 + audioMod);
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
