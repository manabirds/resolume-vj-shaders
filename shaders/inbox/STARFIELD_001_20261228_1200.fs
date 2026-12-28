/*{
  "ISFVSN": "2.0",
  "CREDIT": "Expert VJ",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sharp stellar streaks shoot outward from a protected center void, simulating high-velocity warp travel through deep space.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uDensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.3,
      "MAX": 2.5
    },
    {
      "NAME": "uTrailLength",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.1,
      "MAX": 1.2
    },
    {
      "NAME": "uSpread",
      "TYPE": "float",
      "DEFAULT": 0.15,
      "MIN": 0.02,
      "MAX": 0.5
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
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  float t = TIME * uSpeed;
  vec3 col = vec3(0.0);
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

  if (r > uSpread) {
    const int LAYERS = 4;
    for (int i = 0; i < LAYERS; i++) {
      float fi = float(i) + 1.0;
      float cellId = floor(theta * 5.0 * uDensity * fi);
      float h = fract(sin(cellId * 78.233 + fi * 12.989) * 43758.5453);
      float speedFactor = (1.0 + h * 3.0);
      float dist = fract(r - t * speedFactor * 0.2);
      
      if (dist < uTrailLength) {
        float intensity = smoothstep(uTrailLength, 0.0, dist) * h;
        vec3 starCol = mix(vec3(0.1, 0.8, 1.0), vec3(0.8, 0.2, 1.0), h);
        col += starCol * intensity * (1.0 + audioBoost * 2.0);
      }
    }
  }
  
  col = smoothstep(0.02, 0.08, col);
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
