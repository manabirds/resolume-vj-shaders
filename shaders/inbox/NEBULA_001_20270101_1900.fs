/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Deep space nebula clouds fill the entire frame with ionized gas filaments and glittering stardust.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.2,
      "MIN": 0.8,
      "MAX": 6.0
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 1.3,
      "MIN": 0.4,
      "MAX": 2.5
    },
    {
      "NAME": "uStarfield",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 1.5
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
  
  vec2 p = uv * uScale;
  float noise = sin(p.x + t) * cos(p.y - t) + sin(p.x * 2.0 - t * 0.5) * 0.5;
  noise = abs(noise) * uDensity;
  
  float audioBoost = 1.0 + pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.5;
  vec3 col = mix(vec3(0.05, 0.0, 0.15), vec3(0.0, 0.5, 0.9), noise);
  col += vec3(0.9, 0.2, 0.8) * pow(1.0 - noise, 2.0) * audioBoost;
  
  // Stardust
  float stars = fract(sin(dot(uv, vec2(12.9898, 78.233))) * 43758.5453);
  if (stars > 0.985) {
    col += vec3(1.0) * uStarfield;
  }
  
  gl_FragColor = vec4(col, 1.0);
}
