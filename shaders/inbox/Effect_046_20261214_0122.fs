/*{
  "ISFVSN": "2.0",
  "CATEGORIES": [
    "Effect"
  ],
  "INPUTS": [
    {
      "NAME": "inputImage",
      "TYPE": "image"
    },
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "segments",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 2.0,
      "MAX": 16.0
    },
    {
      "NAME": "chromaSplit",
      "TYPE": "float",
      "DEFAULT": 0.01,
      "MIN": 0.0,
      "MAX": 0.05
    },
    {
      "NAME": "zoomAmount",
      "TYPE": "float",
      "DEFAULT": 0.2,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ],
  "PERSISTENT_BUFFERS": []
}*/
void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    float r = length(p);
    float a = atan(p.y, p.x);
    
    float segmentAngle = 6.2831853 / segments;
    a = mod(a, segmentAngle);
    a = abs(a - segmentAngle * 0.5);
    
    float audioZoom = 1.0 + audioBass * zoomAmount;
    r = r / audioZoom + sin(t + r * 5.0) * 0.02;
    
    vec2 kaleidoUV = vec2(cos(a), sin(a)) * r + 0.5;
    
    vec2 dir = normalize(p + 0.0001);
    vec2 uvR = kaleidoUV + dir * chromaSplit * (1.0 + audioHigh);
    vec2 uvG = kaleidoUV;
    vec2 uvB = kaleidoUV - dir * chromaSplit * (1.0 + audioMed);
    
    vec4 colR = IMG_NORM_PIXEL(inputImage, clamp(uvR, 0.0, 1.0));
    vec4 colG = IMG_NORM_PIXEL(inputImage, clamp(uvG, 0.0, 1.0));
    vec4 colB = IMG_NORM_PIXEL(inputImage, clamp(uvB, 0.0, 1.0));
    
    vec4 finalCol = vec4(colR.r, colG.g, colB.b, 1.0);
    
    float scanline = sin(uv.y * RENDERSIZE.y * 2.0) * 0.05;
    finalCol.rgb -= scanline;
    
    gl_FragColor = finalCol;
}
