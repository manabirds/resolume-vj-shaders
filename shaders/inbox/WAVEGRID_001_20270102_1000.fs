/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A crisp wireframe acoustic mesh tilted at forty-five degrees floats over pure black darkness, rippling with intersecting dual-source sine waves whose colliding crests bloom cleanly into razor-thin luminous nodes.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "uAmplitude", "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.35 },
    { "NAME": "uNodeSize", "TYPE": "float", "DEFAULT": 0.025, "MIN": 0.005, "MAX": 0.06 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * (TWO_PI / 8.0);
  float midPulse = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);

  // 45 degree isometric transformation
  mat2 rot45 = mat2(0.7071, -0.7071, 0.7071, 0.7071);
  vec2 p = rot45 * uv * uScale;

  // Acoustic interference height
  float w1 = sin(p.x * 0.8 + t * 2.0);
  float w2 = cos(p.y * 0.8 - t * 1.7);
  float waveH = (w1 + w2) * (uAmplitude * (1.0 + midPulse * 1.5));

  vec2 displacedP = p + vec2(waveH * 0.5, waveH);
  vec2 gridFract = abs(fract(displacedP) - 0.5);

  // Rhombic grid lines
  float dLineX = gridFract.x;
  float dLineY = gridFract.y;
  float lineSDF = min(dLineX, dLineY);

  float lineAA = smoothstep(0.04, 0.0, lineSDF);
  float crestBloom = smoothstep(0.15, 0.3, waveH) * 2.0;

  // Micro crosshairs at intersections
  vec2 nodeP = fract(displacedP) - 0.5;
  float nodeD = length(nodeP);
  float node = smoothstep(uNodeSize, 0.0, nodeD) * (1.2 + 3.0 * midPulse);

  vec3 cyan = vec3(0.0, 0.85, 1.0);
  vec3 white = vec3(1.0);
  vec3 col = cyan * (lineAA * 0.7 + crestBloom * 0.5) + white * node;

  // Circular aperture safe mask
  float r = length(uv);
  col *= smoothstep(0.65, 0.35, r);
  col = col / (1.0 + col);

  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  col *= smoothstep(0.02, 0.08, luma);

  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
