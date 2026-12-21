/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial plasma ball with jagged electric arcs on a pure pitch-black background for LED overlay.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "uArcCount",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 10.0
    },
    {
      "NAME": "uTurbulence",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uRadius",
      "TYPE": "float",
      "DEFAULT": 0.75,
      "MIN": 0.3,
      "MAX": 1.2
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
#define TWO_PI 6.28318530718

float shapeAudio(float a) {
  return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main(void) {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  if (theta < 0.0) theta += TWO_PI;

  float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
  vec3 col = vec3(0.0);
  float audioBoost = shapeAudio(uAudioHigh);

  // Center core glow
  float core = smoothstep(0.15, 0.0, r);
  col += vec3(0.8, 0.9, 1.0) * core * (1.0 + audioBoost * 2.0);

  // Radial arcs
  for (int i = 0; i < 10; i++) {
    if (float(i) < uArcCount) {
      float id = float(i);
      float baseAngle = (id / uArcCount) * TWO_PI;
      
      // Ridged noise displacement perturbation
      float noise = sin(theta * 3.0 + t * (2.0 + id * 0.2)) * cos(r * 10.0 - t * 3.0);
      float targetAngle = baseAngle + noise * 0.2 * uTurbulence;
      
      float angleDist = abs(mod(theta - targetAngle + TWO_PI, TWO_PI) - TWO_PI * 0.5);
      float arcWidth = 0.02 / (r + 0.1);
      float arcIntensity = smoothstep(arcWidth, 0.0, angleDist);
      
      vec3 arcColor = mix(vec3(0.0, 0.8, 1.0), vec3(0.5, 0.1, 0.9), abs(sin(id + t)));
      col += arcColor * arcIntensity * (1.5 + audioBoost * 3.0) / (r * 2.0 + 0.2);
    }
  }

  // Outer attenuation
  float edgeFade = smoothstep(uRadius, uRadius * 0.3, r);
  col *= edgeFade;

  // Black floor clipping
  float luma = dot(col, vec3(0.299, 0.587, 0.114));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = 1.0;
  if (uAlphaMode) {
    alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
  }

  gl_FragColor = vec4(col, alpha);
}
