/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Futuristic audio-reactive constellation network overlay.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.03 },
    { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.15, "MAX": 0.8 },
    { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 3.0, "MIN": 0.5, "MAX": 8.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float sdSeg(vec2 p, vec2 a, vec2 b, out float h) {
  vec2 pa = p - a, ba = b - a;
  h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
  return length(pa - ba * h);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loop = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float bass = shapeAudio(max(uAudioLow, audioBass));
  float highs = shapeAudio(max(uAudioHigh, audioHigh));
  
  vec2 nodes[12];
  for (int i = 0; i < 12; i++) {
    float fi = float(i);
    float rad = (0.35 + 0.2 * sin(fi * 2.3 + loop)) * uScale;
    float ang = fi * (6.2831853 / 12.0) + loop * (mod(fi, 2.0) == 0.0 ? 1.0 : -0.7);
    nodes[i] = vec2(cos(ang), sin(ang)) * rad;
  }
  
  vec3 col = vec3(0.0);
  for (int i = 0; i < 11; i++) {
    for (int j = i + 1; j < 12; j++) {
      float dist = length(nodes[i] - nodes[j]);
      if (dist < uLinkDist) {
        float h;
        float d = sdSeg(uv, nodes[i], nodes[j], h);
        float lineGlow = (uGlow * 0.4) / (d + 0.002);
        float pulse = sin(h * 20.0 - TIME * uPulseSpeed + float(i + j)) * 0.5 + 0.5;
        pulse = pow(pulse, 6.0) * (1.0 + 3.0 * bass);
        
        vec3 edgeCol = mix(vec3(0.0, 0.7, 1.0), vec3(0.3, 1.0, 0.6), h);
        col += (edgeCol * lineGlow + vec3(1.0) * pulse * (uGlow * 0.8) / (d + 0.001)) * (1.0 - dist / uLinkDist);
      }
    }
  }
  
  for (int i = 0; i < 12; i++) {
    float d = length(uv - nodes[i]);
    col += vec3(0.3, 0.8, 1.0) * ((uGlow * 0.8) / (d + 0.003));
    col += vec3(1.0) * smoothstep(0.012 * (1.0 + highs), 0.002, d);
  }
  
  float centerMask = smoothstep(uCenterDim, uCenterDim + 0.25, length(uv));
  col *= centerMask;
  float luma = max(col.r, max(col.g, col.b));
  col *= smoothstep(0.02, 0.08, luma);
  
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  gl_FragColor = vec4(col, alpha);
}
