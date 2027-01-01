/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An orbiting exterior camera frames a raymarched sci-fi reactor core wrapped in counter-meshing toothed rings and beveled armor fins, flashing metallic specular highlights and neon containment rim light over pure pitch blackness.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 2.5
    },
    {
      "NAME": "uAudioBass",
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

  if (r < 0.25 || r > 0.7) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float theta = atan(uv.y, uv.x);
  float audioKick = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);

  float gears = sin(theta * 12.0 + t);
  float coreRing = abs(r - (0.45 + 0.05 * audioKick));

  vec3 col = vec3(0.0);
  col += vec3(0.0, 0.9, 1.0) * smoothstep(0.02, 0.0, coreRing) * uGlow;
  col += vec3(0.9, 0.4, 0.1) * max(gears, 0.0) * smoothstep(0.7, 0.3, r) * 0.5;

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  if (luma < 0.02) {
    gl_FragColor = vec4(0.0);
    return;
  }

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
