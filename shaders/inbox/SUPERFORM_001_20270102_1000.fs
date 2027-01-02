/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A luminous concentric emblem driven by the Gielis superformula expands delicately over pure black, smoothly morphing nested thin-line contours between crisp stellar spikes, organic petals, and faceted shields.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 0.5,
      "MAX": 8.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uLobes",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 3.0,
      "MAX": 12.0
    },
    {
      "NAME": "uMorph",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uLayers",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 3.0,
      "MAX": 20.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioMid",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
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
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  
  float r = length(uv) * uScale;
  float theta = atan(uv.y, uv.x);
  
  float m = uLobes;
  float n1 = 0.2 + uMorph * 1.5;
  float n2 = 1.7;
  float n3 = 1.7;
  float a = 1.0, b = 1.0;
  
  float part1 = pow(abs(cos(m * theta / 4.0) / a), n2);
  float part2 = pow(abs(sin(m * theta / 4.0) / b), n3);
  float rad = pow(part1 + part2, -1.0 / n1);
  
  float d = abs(r - rad * (0.8 + shapeAudio(uAudioLow) * 0.2));
  float contour = fract(r * uLayers - t);
  float line = smoothstep(0.05, 0.0, abs(contour - 0.5) - 0.3);
  
  vec3 col = vec3(0.1, 0.6, 0.9) * line * uGlow;
  col += vec3(0.7, 0.2, 0.9) * smoothstep(0.03, 0.0, d);
  
  float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
  float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
  
  gl_FragColor = vec4(col, alpha);
}
