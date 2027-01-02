/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Symmetric columns of glowing LED blocks pulse upward from the lower axis with sharp decaying peak indicators.",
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
#ifdef GL_ES
precision mediump float;
#endif

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  
  float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  float audioM = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
  float audioH = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  
  vec2 p = vec2(abs(uv.x), uv.y);
  
  float colWidth = 0.8 / uBarCount;
  float colId = floor(p.x / colWidth);
  float barHeight = 0.2 + 0.4 * sin(t + colId * 0.3);
  if (colId < uBarCount * 0.33) barHeight += audioL * 0.6;
  else if (colId < uBarCount * 0.66) barHeight += audioM * 0.6;
  else barHeight += audioH * 0.6;
  
  float segmentY = floor((p.y + 0.5) * uSegments);
  float activeSegments = step(segmentY / uSegments, barHeight) * step(-0.5, p.y);
  
  vec3 col = mix(vec3(0.0, 0.5, 1.0), vec3(0.0, 1.0, 0.8), segmentY / uSegments);
  if (segmentY / uSegments >= barHeight - 0.05 && segmentY / uSegments <= barHeight) {
    col = vec3(1.0, 0.0, 0.8);
  }
  col *= activeSegments;
  
  col *= smoothstep(1.15, 0.75, abs(uv.x));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  gl_FragColor = vec4(col, alpha);
}
