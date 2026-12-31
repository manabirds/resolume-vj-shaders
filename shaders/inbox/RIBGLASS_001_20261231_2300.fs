/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Vertical fluted glass pillars refract iridescent liquid light gradients into shimmering vertical bands.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uRibs",
      "TYPE": "float",
      "DEFAULT": 24.0,
      "MIN": 4.0,
      "MAX": 64.0
    },
    {
      "NAME": "uRefraction",
      "TYPE": "float",
      "DEFAULT": 0.18,
      "MIN": 0.0,
      "MAX": 0.5
    },
    {
      "NAME": "uIridescence",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float mid = pow(clamp(audioMed + uAudioMid, 0.0, 1.0), 2.5);
    
    float ribCoord = fract(uv.x * uRibs);
    float normalX = sin(ribCoord * 6.2831853);
    
    vec2 refractUV = uv + vec2(normalX * uRefraction, 0.0);
    
    float wave = sin(refractUV.y * 3.0 + t + mid * 2.0);
    vec3 col = vec3(0.5) + 0.5 * cos(6.2831853 * (wave * uIridescence + vec3(0.0, 0.33, 0.67)));
    
    col *= (0.8 + 0.2 * normalX);
    col = col / (1.0 + col);
    
    gl_FragColor = vec4(col, 1.0);
}
