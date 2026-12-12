/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "beamCount", "TYPE": "float", "DEFAULT": 10.0, "MIN": 4.0, "MAX": 20.0 },
    { "NAME": "fanSpread", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "beamColor1", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.9, 1.0] },
    { "NAME": "beamColor2", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.65, 1.0] }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * speed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  vec2 tCirc = vec2(cos(t), sin(t));

  // Mirror symmetry along vertical axis
  uv.x = abs(uv.x);

  float bass = audioBass * 0.4;
  vec3 accCol = vec3(0.0);
  float count = floor(beamCount);

  // Symmetrical V-shaped / X-wing concert laser fan
  for(float i = 0.0; i < 16.0; i += 1.0) {
    if (i >= count) break;
    float sweep = sin(t + i * 0.5) * 0.35;
    float angle = (i / count) * fanSpread - 0.2 + sweep;
    vec2 dir = vec2(cos(angle), sin(angle));

    // Line distance from laser origin at bottom center
    vec2 pOrigin = uv - vec2(0.0, -0.45);
    float proj = dot(pOrigin, dir);
    float dist = length(pOrigin - dir * max(0.0, proj));

    float intensity = 0.004 / (dist + 0.002);
    vec3 beamCol = mix(beamColor1.rgb, beamColor2.rgb, i / count);
    accCol += beamCol * intensity * (1.0 + bass);
  }

  // 3D Perspective Glowing Floor Grid
  if (uv.y < -0.2) {
    float depth = -0.25 / (uv.y + 0.201);
    float gx = abs(fract(uv.x * depth * 2.0 + tCirc.x * 0.5) - 0.5);
    float gz = abs(fract(depth * 0.8 - t * 0.8) - 0.5);
    float grid = smoothstep(0.08, 0.0, min(gx, gz)) * smoothstep(12.0, 0.0, depth);
    accCol += beamColor1.rgb * grid * 0.6;
  }

  accCol *= glowIntensity;

  vec3 hCol = 0.5 + 0.5 * cos(6.28318 * (vec3(0.0, 0.33, 0.67) + hueShift));
  accCol = mix(accCol, accCol * hCol * 1.4, 0.3);

  gl_FragColor = vec4(clamp(accCol, 0.0, 1.0), 1.0);
}
