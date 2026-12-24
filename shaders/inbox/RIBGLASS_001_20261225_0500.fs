/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Vertical fluted ribbed glass refraction with iridescent liquid light gradients.",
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
  vec2 aspectUV = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  float ribCoord = fract(aspectUV.x * uRibs);
  float lensNormal = sin(ribCoord * 6.2831853);
  float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float refOffset = lensNormal * (uRefraction + audioBoost * 0.1);
  
  vec2 warpedUV = uv + vec2(refOffset, sin(aspectUV.y * 4.0 + t) * 0.05);
  
  float flow = sin(warpedUV.x * 10.0 + t) * cos(warpedUV.y * 10.0 - t);
  vec3 col = 0.5 + 0.5 * cos(uIridescence * (flow + t) + vec3(0.0, 2.0, 4.0));
  
  col *= (1.0 - length(aspectUV) * 0.4);
  gl_FragColor = vec4(col, 1.0);
}
