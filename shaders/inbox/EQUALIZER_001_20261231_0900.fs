/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Mirrored columns of discrete glowing LED bricks pulse upward from a suspended horizontal baseline against pure black space, trailing crisp floating peak-hold caps downward under gravity.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "uBarCount",
      "TYPE": "float",
      "DEFAULT": 18.0,
      "MIN": 8.0,
      "MAX": 32.0
    },
    {
      "NAME": "uSegments",
      "TYPE": "float",
      "DEFAULT": 20.0,
      "MIN": 8.0,
      "MAX": 40.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAlphaMode",
      "TYPE": "bool",
      "DEFAULT": true
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float x = abs(uv.x) * uBarCount;
  float barId = floor(x);
  float fx = fract(x);
  
  float audioEnv = mix(pow(clamp(uAudioLow, 0.0, 1.0), 2.5), pow(clamp(uAudioHigh, 0.0, 1.0), 2.5), barId / uBarCount);
  float h = 0.3 + 0.5 * sin(barId * 0.5 + t) + audioEnv * 1.5;
  
  float y = uv.y + 0.4;
  float segY = floor(y * uSegments);
  float fsegY = fract(y * uSegments);
  
  vec3 col = vec3(0.0);
  if (y > 0.0 && y < h && fx < 0.8 && fsegY < 0.8) {
    vec3 segCol = mix(vec3(0.0, 0.7, 1.0), vec3(1.0, 0.1, 0.8), segY / uSegments);
    col = segCol * (1.0 + audioEnv);
  }
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
