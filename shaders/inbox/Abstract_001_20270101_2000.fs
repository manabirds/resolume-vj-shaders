/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "High-saturation iridescent liquid ribbons undulate across the canvas in vibrant psychedelic waves of fluid light.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "uSaturation",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "uWaveCount",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 10.0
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
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  vec2 p = (uv - 0.5) * uScale;
  
  float wave = sin(p.x * uWaveCount + t + sin(p.y * 3.0 + t) * 1.5);
  wave += cos(p.y * (uWaveCount * 0.8) - t * 1.2 + audioMod * 2.0);
  
  float stripe = abs(wave);
  float intensity = 1.0 / (stripe + 0.2);
  
  vec3 col = 0.5 + 0.5 * cos(p.x * 3.0 + wave + vec3(0.0, 2.0, 4.0) + t);
  col *= intensity * uSaturation * 0.6;
  col += vec3(0.2, 0.5, 0.9) * audioMod;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
