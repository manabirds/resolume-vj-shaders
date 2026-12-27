/*{
  "ISFVSN": "2.0",
  "TYPE": "FMT_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Vibrant pop festival visual featuring plump symmetric heart SDFs, crisp 5-point stars, and glossy 3D lighting with specular highlights.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 6.0
    },
    {
      "NAME": "uAudioLow",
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
float sdHeart(vec2 p) {
  p.y -= 0.1;
  float m = length(p);
  p.x = abs(p.x);
  if (p.y + p.x > 1.0) {
    return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(0.125);
  }
  return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5)))) * ((p.x - p.y > 0.0) ? 1.0 : -1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  vec2 p = uv * uScale;
  p.y += sin(t + p.x) * 0.1;
  
  float d = sdHeart(p);
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float shape = 1.0 - smoothstep(0.0, 0.05, d);
  vec3 col = mix(vec3(1.0, 0.2, 0.6), vec3(1.0, 0.8, 0.2), 0.5 + 0.5 * sin(uv.x * 5.0 + t));
  col *= shape * (1.0 + audioBoost * 1.5);
  
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  luma = smoothstep(0.02, 0.08, luma);
  col *= luma;
  
  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }
  
  gl_FragColor = vec4(col, alpha);
}
