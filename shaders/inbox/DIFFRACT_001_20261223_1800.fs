/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Optical diffraction grating interference pattern.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 15.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.05 },
    { "NAME": "uSlits", "TYPE": "float", "DEFAULT": 10.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 },
    { "NAME": "uBeamSharpness", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}
*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
vec3 spectralDispersion(float x, float disp) { return vec3(sin(x - disp), sin(x), sin(x + disp)) * 0.5 + 0.5; }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv) * uScale;
    float theta = atan(uv.y, uv.x);
    
    float interference = sin(theta * uSlits + r * uDispersion - t * 2.0);
    float beam = pow(abs(interference), uBeamSharpness) / (r + 0.1);
    
    float kick = shapeAudio(uAudioLow);
    float shimmer = shapeAudio(uAudioHigh);
    beam *= (1.0 + kick * 2.0 + shimmer);
    
    vec3 col = spectralDispersion(r * 2.0 - t, uDispersion) * beam;
    col *= smoothstep(0.0, 1.0, r * uCenterDim + 0.5);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
