/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Vertical translucent glass pillars refract rolling chromatic liquid gradients across the full frame without external textures.",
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
  vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float xRib = uv.x * uRibs;
  float ribCell = fract(xRib);
  float ribNorm = sin(ribCell * 6.2831853);
  
  float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float refractOffset = ribNorm * (uRefraction + audioMod * 0.1);
  
  float flowCoord = uv.y + sin(t) * 0.2 + cos(xRib * 0.5) * 0.1;
  float phase = flowCoord * 3.14159265 * uIridescence + t;
  
  vec3 col = 0.5 + 0.5 * cos(phase + vec3(0.0, 2.0, 4.0));
  col *= (0.7 + 0.3 * ribNorm);
  col += vec3(0.1, 0.2, 0.3) * audioMod;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
