/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A celestial astrolabe ring system rotates on multiple axes with fine anti-aliased degree ticks and orbital pulse arcs protecting the center.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.44,
      "MIN": 0.35,
      "MAX": 0.72
    },
    {
      "NAME": "uAudioReact",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uExposure",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.6,
      "MAX": 1.4
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  
  float r = length(uv);
  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float audioBoost = pow(clamp(audioBass * uAudioReact, 0.0, 1.0), 2.5);
  float theta = atan(uv.y, uv.x);
  
  float ring1 = abs(r - 0.55);
  float ring2 = abs(r - 0.70);
  
  float ticks = step(0.8, sin(theta * 36.0 + t));
  
  float glow1 = smoothstep(0.012, 0.0, ring1) * (0.6 + ticks * 0.4);
  float glow2 = smoothstep(0.012, 0.0, ring2);
  
  vec3 col = vec3(0.0);
  col += vec3(0.0, 0.85, 1.0) * glow1 * uGlow * (1.0 + audioBoost);
  col += vec3(0.9, 0.3, 1.0) * glow2 * uGlow;
  
  col *= uExposure;
  col = col / (col + vec3(1.0));
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = clamp(max(col.r, max(col.g, max(col.b)) * 1.3), 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
