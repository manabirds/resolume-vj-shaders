/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Simulated dual-axis laser scan wings flash razor-sharp geometric vectors with intense vertex dwell dots.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uSpread",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 1.8
    },
    {
      "NAME": "uDwell",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioGain",
      "TYPE": "float",
      "DEFAULT": 0.75,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  uv.x = abs(uv.x);
  vec2 p = uv * uSpread;
  
  vec2 a = vec2(0.0, 0.4 + sin(t) * 0.1);
  vec2 b = vec2(0.5 * uSpread, -0.4 + cos(t) * 0.1);
  
  vec2 pa = p - a, ba = b - a;
  float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
  float d = length(pa - ba * h);
  
  float dwell = (exp(-length(p - a) * 25.0) + exp(-length(p - b) * 25.0)) * uDwell;
  float lineIntensity = uGlow / (d * 40.0 + 0.1) + dwell;
  
  vec3 col = vec3(lineIntensity * 0.2, lineIntensity * 0.9, lineIntensity * 1.2);
  col += vec3(dwell * 1.5);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
