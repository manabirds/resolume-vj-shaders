/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Iridescent liquid light gradients refract through vertical fluted ribbed glass pillars, partitioning the screen into shimmering cylindrical optical strips.",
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
  float loopProgress = mod(TIME * uSpeed * 0.3, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  float ribCoord = fract(uv.x * uRibs) - 0.5;
  float lensNormal = sin(ribCoord * 3.14159);
  
  vec2 warpedUV = uv + vec2(lensNormal * uRefraction, t * 0.1);
  float pattern = sin(warpedUV.x * 5.0 + t) * cos(warpedUV.y * 5.0 - t);
  
  vec3 col = 0.5 + 0.5 * cos(pattern * uIridescence + vec3(0.0, 2.0, 4.0));
  col *= (1.0 - abs(ribCoord) * 0.5);
  
  col = (1.0 - exp(-col * 1.3));
  gl_FragColor = vec4(col, 1.0);
}
