/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Live camera footage fractures into kaleidoscopic radial prism tiles with bold chromatic edge splits and rhythmic horizontal scanline tears that punch and snap cleanly back into focus on each beat.",
  "INPUTS": [
    { "NAME": "inputImage", "TYPE": "image" },
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "prismSlices", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 16.0 },
    { "NAME": "chromaticSplit", "TYPE": "float", "DEFAULT": 0.035, "MIN": 0.0, "MAX": 0.12 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "zoomPulse", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
void main() {
  vec2 normUV = gl_FragCoord.xy / RENDERSIZE.xy;
  vec2 centeredUV = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

  float beatKick = pow(clamp(audioBass, 0.0, 1.0), 2.5);
  float tLoop = mod(TIME * speed, 8.0) * 0.785398;

  // Beat-gated scanline shear tear
  float scanlineId = floor(normUV.y * 36.0);
  float scanHash = fract(sin(scanlineId * 128.45 + floor(TIME * 8.0)) * 43758.5453);
  float shear = (scanHash > 0.75 ? (scanHash - 0.75) * 0.2 : 0.0) * (glitchIntensity + beatKick * 0.5);
  centeredUV.x += shear;

  // Polar kaleidoscope fold
  float r = length(centeredUV);
  float theta = atan(centeredUV.y, centeredUV.x);
  float slice = 6.2831853 / prismSlices;
  float foldedTheta = abs(mod(theta + tLoop, slice) - slice * 0.5);

  // Radial zoom pulse snap
  r /= (1.0 + beatKick * zoomPulse * 0.5);
  vec2 warpedCentered = vec2(cos(foldedTheta), sin(foldedTheta)) * r;
  vec2 sampleUV = warpedCentered * (min(RENDERSIZE.x, RENDERSIZE.y) / RENDERSIZE.xy) + 0.5;

  // 3-Channel RGB Chromatic Aberration Split
  vec2 rOffset = normalize(warpedCentered + 1e-4) * chromaticSplit * (1.0 + beatKick);
  vec2 bOffset = -rOffset;

  vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(sampleUV + rOffset, 0.0, 1.0));
  vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(sampleUV, 0.0, 1.0));
  vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(sampleUV + bOffset, 0.0, 1.0));

  vec3 col = vec3(colR.r, colG.g, colB.b);

  // Prism facet edge highlight glint
  float facetEdge = smoothstep(0.0, 0.04, abs(mod(theta + tLoop, slice) - slice * 0.5));
  col += (1.0 - facetEdge) * primaryColor.rgb * 0.45 * (1.0 + beatKick);

  gl_FragColor = vec4(col, 1.0);
}
