/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3D光源ブルータリスト構造・メタルハイライト",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 4.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.1,
      "MAX": 1.5
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (2.0 * 3.14159265 / 8.0);
  vec2 p = uv * scale;
  
  // Keep center safe
  float rCenter = length(p);
  if (rCenter < 0.4) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  // SDF structural repeating monoliths
  vec2 q = abs(mod(p + vec2(sin(t)*0.2, cos(t)*0.2), 1.0) - 0.5);
  float d = min(q.x, q.y);
  float line = smoothstep(0.04, 0.01, d);
  
  // 3D normal lighting approximation
  vec3 normal = normalize(vec3(q.x - 0.25, q.y - 0.25, 0.5));
  vec3 lightDir = normalize(vec3(sin(t*2.0), cos(t*2.0), 0.7));
  float diff = max(dot(normal, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0,0,-1)), 0.0), 16.0);
  
  vec3 col = vec3(0.9, 0.1, 0.2) * (diff + spec * 2.0) * line * glowIntensity;
  col += vec3(0.1, 0.5, 0.9) * (1.0 - smoothstep(0.0, 0.5, rCenter)) * 0.3;
  
  col = (1.0 - exp(-col * 1.3));
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
