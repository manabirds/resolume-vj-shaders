/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Stepped annular prism rings refract simulated lighthouse beams around a pristine pitch-black core. [Layer3 / Blend: Add or Screen]",
  "INPUTS": [
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.42,
      "MIN": 0.35,
      "MAX": 0.72
    },
    {
      "NAME": "uRingDensity",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 4.0,
      "MAX": 28.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uSweepSpeed",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 2.5
    }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float r = length(uv);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float angle = atan(uv.y, uv.x);
    float t = mod(TIME * uSweepSpeed, 8.0) * 0.78539816;
    float rings = fract(r * uRingDensity - t * 0.5);
    float prism = abs(dFdx(rings)) + abs(dFdy(rings));
    float beam = sin(angle * 3.0 + t * 2.0) * 0.5 + 0.5;
    float intensity = smoothstep(0.0, 0.2, rings) * (1.0 - smoothstep(0.8, 1.0, rings));
    intensity *= beam * (1.0 / (r + 0.2));
    vec3 col = vec3(0.1, 0.6, 1.0) * intensity;
    col += vec3(0.8, 0.2, 0.9) * intensity * uDispersion;
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
