/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Iridescent liquid light gradients refract through vertical fluted glass pillars, creating shimmering vertical caustic light bands.",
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
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float bass = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  
  float ribCoord = fract(uv.x * uRibs);
  float lens = sin(ribCoord * 6.2831853);
  vec2 refUv = uv + vec2(lens * uRefraction, 0.0);
  
  vec3 col = vec3(
    sin(refUv.y * uIridescence + t) * 0.5 + 0.5,
    cos(refUv.x * uIridescence - t * 1.2) * 0.5 + 0.5,
    sin(length(refUv) * uIridescence + t * 0.8) * 0.5 + 0.5
  );
  
  col *= (1.0 + lens * 0.5) * (1.0 + bass * 1.5);
  col = col / (col + vec3(1.0));
  gl_FragColor = vec4(col, 1.0);
}
