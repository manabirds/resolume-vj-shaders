/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "rgbSplit", "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.01, "MAX": 0.25 },
    { "NAME": "streamFlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "brightness", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 1.8 }
  ]
}*/
float hash11(float p) {
  p = fract(p * 0.1031);
  p *= p + 33.33;
  p *= p + p;
  return fract(p);
}

float dataBlock(vec2 p, float offset, float t) {
  p.x += offset;
  vec2 id = floor(vec2(p.x * 12.0, p.y * sliceDensity));
  float rnd = hash11(id.x * 7.13 + id.y * 31.41 + floor(t * 8.0));
  if (rnd > 0.72) {
    return step(0.2, fract(p.x * 12.0)) * step(0.3, fract(p.y * sliceDensity));
  }
  return 0.0;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0);
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
  
  // Horizontal slice glitch displacement
  float sliceId = floor(uv.y * sliceDensity);
  float sliceRnd = hash11(sliceId + floor(t * 4.0));
  float shift = (sliceRnd > 0.65 ? (sliceRnd - 0.5) * 0.25 : 0.0) * (1.0 + beat * 1.5);
  uv.x += shift;
  
  // Vertical streaming motion
  vec2 streamUV = uv + vec2(0.0, t * streamFlow);
  
  // Chromatic split sampling
  float split = rgbSplit * (0.5 + 0.5 * sin(t * 6.2831853 / 8.0)) + beat * 0.04;
  float r = dataBlock(streamUV, split, t);
  float g = dataBlock(streamUV, 0.0, t);
  float b = dataBlock(streamUV, -split, t);
  
  // Scanning neon grid lines
  float scanline = sin(uv.y * 220.0 + t * 20.0) * 0.2 + 0.8;
  vec3 col = vec3(r, g * 0.9, b * 1.2) * scanline * brightness;
  
  // Edge cutoff to keep frame aesthetic
  col *= smoothstep(1.3, 0.2, length(uv));
  
  // Strict Layer 3 Alpha rule (max channel)
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
